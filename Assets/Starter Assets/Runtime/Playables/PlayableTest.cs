using System.Collections.Generic;
using StarterAssets;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

[RequireComponent(typeof(Animator))]
public class PlayableTest : MonoBehaviour
{
    #region Unity API
    
    private void Awake()
    {
        _animator = GetComponent<Animator>();
        
    }
    void Start()
    {
        _controller = GetComponent<CharacterController>();
        
        _graph = PlayableGraph.Create("PlayableTest");
        _graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
        var outputPlayable = AnimationPlayableOutput.Create(_graph, "AnimationPlayableOutput", _animator);

        _animPlayableMixer = AnimationLayerMixerPlayable.Create(_graph, 2, false);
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
        
        _graph.Play();
        
        _randomIdleTimer = _timeBeforeRandomIdle;
    }

    private void Update()
    {
        _graph.Evaluate(Time.deltaTime * _tickRate);
        _animPlayableMixer.SetInputWeight(0, _isAvatarMaskHandled ? 1 : _controllerInputWeightMixer);
        _animPlayableMixer.SetInputWeight(1, 1 - _controllerInputWeightMixer);

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            Debug.Log("Right Button pressed");
            Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, 3);

            if (hit.transform.GetComponent<ItemWithPlayable>() != null)
            {
                Debug.Log($"Hit {hit.transform.name}");
                var item = hit.transform.gameObject.GetComponent<ItemWithPlayable>();
                _animPlayableMixer.DisconnectInput(1);
                var animationClip = AnimationClipPlayable.Create(_graph,GetItemClip(item));
                _graph.Connect(animationClip, 0, _animPlayableMixer, 1);
                _hasToFindIdleClip = false;
                _hasToTransition = true;
            }
        }
        
        if(!_hasToFindIdleClip && !_hasToTransition && !_hasToFindAnimatorController && !_hasToFindItemClip)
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
            
            _clipDuration -= Time.deltaTime;

            if (_clipDuration <= 0f || (_animator.GetCurrentAnimatorStateInfo(0).fullPathHash == Animator.StringToHash("Base Layer.Idle Walk Run Blend") && _animator.GetFloat("Speed") > 0))
            {
                _hasToTransition = false;
                _hasToFindAnimatorController  = true;
                Debug.Log($"Exiting animation");
            }
        }

        if (_hasToFindAnimatorController)
        {
            _controllerInputWeightMixer = Mathf.MoveTowards(_controllerInputWeightMixer, 1, Time.deltaTime * _tickRate * _transitionDuration);
            
            _backToAnimControllerTimer += Time.deltaTime;

            if (_backToAnimControllerTimer >= _transitionDuration)
            {
                _hasToFindAnimatorController = false;
                _backToAnimControllerTimer = 0f;
            }
        }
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
    private AnimationLayerMixerPlayable _animPlayableMixer;
    [SerializeField] private RuntimeAnimatorController _animatorController;
    
    // Transition parameters
    [SerializeField] private float _timeBeforeRandomIdle = 4f;
    private float _randomIdleTimer;
    private bool _hasToFindIdleClip;
    private bool _hasToFindItemClip;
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
    
    [SerializeField] private KeyCode _interactionInput = KeyCode.Mouse1;


    #endregion
}
