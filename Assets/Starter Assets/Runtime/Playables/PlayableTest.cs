using System;
using System.Collections.Generic;
using StarterAssets;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Animator))]
public class PlayableTest : MonoBehaviour
{
    #region Unity API
    
    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _rigBuilder = GetComponent<RigBuilder>();
        
    }
    void Start()
    {
        _controller = GetComponent<CharacterController>();
        _thirdPersonController = GetComponent<ThirdPersonController>();
        _inputs = GetComponent<StarterAssetsInputs>();
        _camera =  Camera.main;
        _graph = PlayableGraph.Create("PlayableTest");
        _graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
        var outputPlayable = AnimationPlayableOutput.Create(_graph, "AnimationPlayableOutput", _animator);

        _animPlayableMixer = AnimationLayerMixerPlayable.Create(_graph, 3, false);
        _animPlayableMixer.SetLayerMaskFromAvatarMask(1, _upperBodyMask);
        
        var animatorControllerPlayable = AnimatorControllerPlayable.Create(_graph, _animatorController);
        var secondTestAnimationPlayable = AnimationClipPlayable.Create(_graph, _secondAnimationClip);
        
        //_animPlayableMixer.ConnectInput(0, animatorControllerPlayable, 0);
        _graph.Connect(animatorControllerPlayable, 0, _animPlayableMixer, 0);
        _animPlayableMixer.SetInputWeight(0, 1);
        
        //_animPlayableMixer.ConnectInput(0, secondTestAnimationPlayable, 1);
        _graph.Connect(secondTestAnimationPlayable, 0, _animPlayableMixer, 1);
        _animPlayableMixer.SetInputWeight(1, 0);
        
        outputPlayable.SetSourcePlayable(_animPlayableMixer);

        _rigBuilder.Build(_graph);
        _graph.Play();
        
        _randomIdleTimer = _timeBeforeRandomIdle;
    }

    private void Update()
    {
        _rigBuilder.SyncLayers();
        
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            _hasToMoveSword = true;
            if(_animator.GetBool("hasToWithdrawSword"))
            {
                _animator.SetBool("hasToWithdrawSword", false);
                _animator.SetBool("hasToSheatSword", true);
            }
            else 
            {
                _animator.SetBool("hasToWithdrawSword", true);
                _animator.SetBool("hasToSheatSword", false);
            }
        }
        
        var weightArray = _swordConstraints.data.sourceObjects;
        Vector3 BeltPoint = weightArray[0].transform.position;
        Vector3 HandPoint = weightArray[1].transform.position;
        float pointsDistance = (BeltPoint - HandPoint).sqrMagnitude;

        if (_hasToMoveSword)
        {
            if(_animator.GetBool("hasToWithdrawSword") &&
               pointsDistance <= 0.2f)
            {

                    weightArray.SetWeight(0,1);
                    weightArray.SetWeight(1, 0);
                    _swordConstraints.data.sourceObjects = weightArray;
                
            }
            else if (!_animator.GetBool("hasToWithdrawSword") && pointsDistance <= 0.3f)
            {
                weightArray.SetWeight(0,0);
                weightArray.SetWeight(1, 1);
                _swordConstraints.data.sourceObjects = weightArray;
            }
            _hasToMoveSword = false;
            _graph.Evaluate(Time.deltaTime * _tickRate);    
        }

        else if (_hasToMoveSword &&
                 pointsDistance > 0.3f)
        {
            _graph.Evaluate(Time.deltaTime * _tickRate);    
            return;
        }
            
        _graph.Evaluate(Time.deltaTime * _tickRate);
        _animPlayableMixer.SetInputWeight(0, _isAvatarMaskHandled ? 1 : _controllerInputWeightMixer);
        _animPlayableMixer.SetInputWeight(1, 1 - _controllerInputWeightMixer);
        _animPlayableMixer.SetInputWeight(2, _controllerItemsInputWeightMixer);

        if(!_hasToFindIdleClip && !_hasToTransition && !_hasToFindAnimatorController && !_hasToPlayItemClip && !_hasToMoveSword)
        {
            _randomIdleTimer -= Time.deltaTime;
        }
        if (_randomIdleTimer <= 0f)
        {
            _hasToFindIdleClip = true;
            _randomIdleTimer = _timeBeforeRandomIdle;
        }
        
        if(_hasToFindIdleClip)
        {
            _animPlayableMixer.DisconnectInput(1);
            var animationClip = AnimationClipPlayable.Create(_graph,GetRandomIdleClip());
            _graph.Connect(animationClip, 0, _animPlayableMixer, 1);
            _hasToFindIdleClip = false;
            _hasToTransition = true;
        }

        if (_hasToTransition)
        {
            _controllerInputWeightMixer = Mathf.MoveTowards(_controllerInputWeightMixer, 0, Time.deltaTime * _tickRate * _transitionDuration);
            
            _clipDuration -= Time.deltaTime * _tickRate;

            if (_clipDuration <= 0f || (_animator.GetCurrentAnimatorStateInfo(0).fullPathHash == Animator.StringToHash("Base Layer.Idle Walk Run Blend") && _animator.GetFloat("Speed") > 0))
            {
                _hasToTransition = false;
                _hasToFindAnimatorController  = true;
                Debug.Log($"Exiting animation");
            }
        }
        
        if (_hasToPlayItemClip)
        {
            bool isMoving = _inputs.move.sqrMagnitude > 0.01f;
            _hasToTransition  = false;

            if (!_hasReachedTarget)
            {
                Vector3 toTarget = _targetPosition - transform.position;
                toTarget.y = 0;
                
                if (toTarget.magnitude > 0.5f)
                {
                    _controller.Move(toTarget.normalized * Time.deltaTime *
                                     _tickRate * _approachSpeed);
                    _animator.SetFloat("Speed", _controller.velocity.magnitude);
                    RotateTowards(toTarget);
                }
                else
                {
                    Vector3 toItem = _lookAtPosition - transform.position;
                    toItem.y = 0;
                    RotateTowards(toItem);
                    bool isFacingItem = Vector3.Angle(transform.forward, toItem) <= _arrivalAngle;
                    if (isFacingItem)
                    {
                        _hasReachedTarget = true;
                        _animator.SetFloat("Speed", 0f);
                        _thirdPersonController.MoveSpeed = 2f;
                        _thirdPersonController.enabled = true; 
                        _itemAnimationClip.SetTime(0);
                        _itemAnimationClip.Play();
                    }
                    
                }
            }

            else
            {
                float timeCursor = Time.deltaTime * _tickRate * _transitionDuration;
                _clipDuration -= Time.deltaTime * _tickRate;

                if (_clipDuration > 0f && !isMoving)
                    _controllerItemsInputWeightMixer =
                        Mathf.MoveTowards(_controllerItemsInputWeightMixer, 1, timeCursor);
                else
                {
                    _controllerItemsInputWeightMixer =
                        Mathf.MoveTowards(_controllerItemsInputWeightMixer, 0, timeCursor);
                    if (_controllerItemsInputWeightMixer <= 0)
                    {
                        _hasToPlayItemClip = false;
                        _hasReachedTarget = false;
                        Debug.Log($"Exiting item animation");
                    }
                }
            }
        }

        if (_hasToFindAnimatorController)
        {
            _controllerInputWeightMixer = Mathf.MoveTowards(_controllerInputWeightMixer, 1, Time.deltaTime * _tickRate * _transitionDuration);
            
            _backToAnimControllerTimer += Time.deltaTime * _tickRate;

            if (_backToAnimControllerTimer >= _transitionDuration)
            {
                _hasToFindAnimatorController = false;
                _backToAnimControllerTimer = 0f;
            }
        }
        
        if (_currentItem != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("Right Button pressed");
            
                _targetPosition = _currentItem.m_targetPoint.position;
                _lookAtPosition = _currentItem.m_targetPoint.position;
                _thirdPersonController.Speed = 0;
                _cameraTargetRotation = _thirdPersonController.CinemachineCameraTarget.transform.rotation;
                _thirdPersonController.enabled = false; 
                _animPlayableMixer.DisconnectInput(2);
                _itemAnimationClip = AnimationClipPlayable.Create(_graph,GetItemClip(_currentItem));
                _itemAnimationClip.Pause();
                _graph.Connect(_itemAnimationClip, 0, _animPlayableMixer, 2);
                _hasToFindIdleClip = false;
                _hasToPlayItemClip = true;
        }   
    }
    
    private void LateUpdate()
    {
        if (!_thirdPersonController.enabled)
            _thirdPersonController.CinemachineCameraTarget.transform.rotation = _cameraTargetRotation;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out ItemWithPlayable item)) _currentItem = item;
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.TryGetComponent(out ItemWithPlayable item) && item == _currentItem) _currentItem = null;
    }

    private bool RotateTowards(Vector3 direction)
    {
        if(direction.sqrMagnitude < 0.0001f) return true;
        Quaternion target = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, target, Time.deltaTime * _tickRate * _turnSpeed);
        return Quaternion.Angle(transform.rotation, target) < 2f;
    }
    
    void OnDestroy()
    {
        _graph.Destroy();
    }

    private AnimationClip GetRandomIdleClip()
    {
        int randomIndex = Random.Range(0, _animationClipList.Count);
        _clipDuration = _animationClipList[randomIndex].length;
        Debug.Log($"Clip from {randomIndex} is {_animationClipList[randomIndex].name}");
        return _animationClipList[randomIndex];
    }
    
    private AnimationClip GetItemClip(ItemWithPlayable item)
    {
        _clipDuration = item.m_animationClip.length;
        Debug.Log($"Clip from {item} is {item.m_animationClip}");
        return item.m_animationClip;
    }
    
    #endregion
    
    #region Private and Protected

    private PlayableGraph _graph;
    private Animator _animator;
    [SerializeField] private List<AnimationClip> _animationClipList = new List<AnimationClip>();
    [SerializeField] private AnimationClip _secondAnimationClip;
    [SerializeField] [Range(0, 2)] private float _tickRate = 1f;
    [SerializeField] [Range(0, 1)] private float _controllerInputWeightMixer = 1f;
    private float _controllerItemsInputWeightMixer = 0f;
    private AnimationLayerMixerPlayable _animPlayableMixer;
    [SerializeField] private RuntimeAnimatorController _animatorController;
    
    // Transition parameters
    [SerializeField] private float _timeBeforeRandomIdle = 4f;
    private float _randomIdleTimer;
    private bool _hasToFindIdleClip;
    private bool _hasToPlayItemClip;
    private bool _hasToTransition;
    private float _clipDuration;
    private bool _hasToFindAnimatorController;
    private float _backToAnimControllerTimer;
    [SerializeField] private float _transitionDuration = 0.5f;
    
    //Avatar mask
    [Header("Avatar Mask Settings")] [SerializeField]
    private bool _isAvatarMaskHandled;
    [SerializeField] private AvatarMask _upperBodyMask;
    private CharacterController _controller;
    
    // Interaction
    private Camera _camera;
    [SerializeField] private KeyCode _interactionInput = KeyCode.Mouse1;
    private Vector3 _targetPosition;
    private AnimationClipPlayable _itemAnimationClip;
    private bool _hasReachedTarget;
    
    private ThirdPersonController _thirdPersonController;
    private StarterAssetsInputs _inputs;
    private Vector3 _lookAtPosition;
    [SerializeField] private float _approachSpeed = 1.5f;
    [SerializeField] private float _turnSpeed = 540f;
    [SerializeField] private float _arrivalAngle = 10f;
    private Quaternion _cameraTargetRotation;
    private ItemWithPlayable _currentItem;
    private RigBuilder _rigBuilder;
    
    // Sword sheating and withdrawing
    [SerializeField] private MultiParentConstraint _swordConstraints;
    private bool _hasToMoveSword;

    #endregion
}
