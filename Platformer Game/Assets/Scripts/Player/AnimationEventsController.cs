using UnityEngine;

public class AnimationEventsController : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource _audioSource;
    public AudioClip _stepClip;

    [Header("FXs")]
    public ParticleSystem _leftStepParticles;
    public ParticleSystem _rightStepParticles;

    [Header("References")]
    public Animator animator;
    public MovementStateMachine stateM;

    private void Start()
    {
        stateM = GetComponent<MovementStateMachine>();
    }

    public void LeftStep()
    {
        PlayStepSound();
        PlayStepParticles(_leftStepParticles);
    }
    public void RightStep()
    {
        PlayStepSound();
        PlayStepParticles(_rightStepParticles);
    }
    private void PlayStepSound()
    {
        //Algum dia colocar tipos de chão
        _audioSource.Play();
    }
    private void PlayStepParticles(ParticleSystem particles)
    {
        //Algum dia colocar tipos de partícula
        particles.Play();
    }
    public void AnimationJumpEvent()
    {
    }
}
