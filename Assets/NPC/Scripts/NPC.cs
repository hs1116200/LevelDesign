using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class NPC : MonoBehaviour, IHit
{
    GameObject target; // Ref. to target object
    Sight sight; // Ref. to sight component
    PlayerMovement playerMovement;
    public float rotationRate = 180f;// Rate at which NPC rotates towards target
    public UnityEvent OnTagPlayer = new UnityEvent();
    Animator animator;
    Scene scene;

    void Awake()
    {
        sight = GetComponentInChildren<Sight>();
        playerMovement = GetComponent<PlayerMovement>();
        target = GameObject.FindWithTag("Player");
        sight.target = target;
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (sight.CanSeeTarget())
        {
            Vector3 lookDirection = Vector3.ProjectOnPlane(target.transform.position - transform.position, Vector3.up);
            Quaternion newRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, newRotation, rotationRate * Time.deltaTime);
            playerMovement.moveDirection = target.transform.position - transform.position;
        }
        else
        {
            playerMovement.moveDirection = Vector3.zero;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject == target)
        {
            //Debug.Log("Collided with target");
            scene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(scene.buildIndex);
            OnTagPlayer.Invoke();

            if (collision.gameObject.TryGetComponent<IHit>(out var hit))
            {
                hit.Hit(gameObject);
            }
        }
    }

    public void Hit(GameObject other)
    {
        Debug.Log($"I {gameObject.name} got hit by {other.name}");
        animator.SetTrigger("Hit");
    }
}
