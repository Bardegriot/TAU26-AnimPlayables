using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

[RequireComponent(typeof(Animator))]
public class PlayableTest : MonoBehaviour
{
    private void Awake()
    {
        _animator = GetComponent<Animator>();
        
    }
    void Start()
    {
        _graph = PlayableGraph.Create("PlayableTest");
        _graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
        var outputPlayable = AnimationPlayableOutput.Create(_graph, "AnimationPlayableOutput", _animator);
        var firstTestAnimationPlayable = AnimationClipPlayable.Create(_graph, _animationClip);
        var secondTestAnimationPlayable = AnimationClipPlayable.Create(_graph, _secondAnimationClip);

        _animPlayableMixer = AnimationMixerPlayable.Create(_graph, 2);
        
        _animPlayableMixer.ConnectInput(0, firstTestAnimationPlayable, 0);
        _animPlayableMixer.SetInputWeight(0, 1);
        
        _animPlayableMixer.ConnectInput(1, secondTestAnimationPlayable, 0);
        _animPlayableMixer.SetInputWeight(1, 0);
        
        outputPlayable.SetSourcePlayable(_animPlayableMixer);
        
        _graph.Play();
    }

    private void Update()
    {
        _graph.Evaluate(Time.deltaTime * _tickRate);
        _animPlayableMixer.SetInputWeight(0, _mixerInputWeight);
        _animPlayableMixer.SetInputWeight(1, 1 - _mixerInputWeight);
    }
    
    void OnDestroy()
    {
        _graph.Destroy();
    }

    private PlayableGraph _graph;
    private Animator _animator;
    [SerializeField] private AnimationClip _animationClip;
    [SerializeField] private AnimationClip _secondAnimationClip;
    [SerializeField] [Range(0, 2)] private float _tickRate = 1f;
    [SerializeField] [Range(0, 1)] private float _mixerInputWeight = 1f;
    private AnimationMixerPlayable _animPlayableMixer;
}
