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

        if (animator.GetBool("Jump"))
        {
            animator.CrossFade("RunJumpD", 0.3f,0);
            animator.ResetTrigger("Jump");
        }
    }

    public void RightStep()
    {
        PlayStepSound();
        PlayStepParticles(_rightStepParticles);

        if (animator.GetBool("Jump"))
        {
            animator.CrossFade("RunJumpE", 0.3f,0);
            animator.ResetTrigger("Jump");
        }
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
        stateM.PassEvent("jump");
    }
}
