using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FootSteps : MonoBehaviour
{
    public GameObject footstep;
    private float moveInput;
    PlayerJump playerJump;

    void Start()
    {
        footstep.SetActive(false);
        playerJump = GetComponent<PlayerJump>();
    }

    private void Update()
    {
        bool grounded = playerJump.grounded;
        moveInput = UserInput.instance.MoveInput.x;
        if (moveInput != 0 && grounded==true)
        {
            footsteps();
        }
        else
        {
            StopFootsteps();
        }
    }

    void footsteps()
    {
        footstep.SetActive(true);
    }

    void StopFootsteps()
    {
        footstep.SetActive(false);
    }

}
