using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject character;
    [SerializeField] private ParticleSystem deathParticles;

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Vehicle") && character.activeSelf)
        {
            Kill(collision.GetContact(0).point);
        }
    }

    public void Kill(Vector3 collisionPoint)
    {
        character.SetActive(false);

        //character collision 
        deathParticles.transform.position = collisionPoint;
        deathParticles.transform.LookAt(transform.position + Vector3.up);

        deathParticles.Play();

        gameManager.PlayerCollision();
    }

    public void Reset()
    {
        //reset character
        character.SetActive(true);
        //can be modified hehe
        deathParticles.Clear();
    }
}
