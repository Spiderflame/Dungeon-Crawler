using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PlayerController))]
public class PlayerInput : MonoBehaviour
{
    public KeyCode forward = KeyCode.W;
    public KeyCode back = KeyCode.S;
    public KeyCode left = KeyCode.A;
    public KeyCode right = KeyCode.D;
    public KeyCode turnLeft = KeyCode.Q;
    public KeyCode turnRight = KeyCode.E;
    public KeyCode run = KeyCode.LeftShift;
    public KeyCode tab = KeyCode.Tab;
    public bool statusOpen = false;
    public bool canMove = true;
    public CharcterStatUI CS_UI;
    
    PlayerController controller;

    public BaseChar h;
    public int hIndex;

    public BaseChar[] hList;

    public GameObject arrowStat;

    private void Awake()
    {
        controller = GetComponent<PlayerController>();
        GameObject[] h = GameObject.FindGameObjectsWithTag("Hero");

        hList = new BaseChar[h.Length];

        for (int i = 0; i < h.Length; i++)
        {
            hList[i] = h[i].GetComponent<BaseChar>();
        }

    }

    private void Update()
    {
        if(canMove){
            if (Input.GetKeyUp(forward)) controller.MoveForward();
            if (Input.GetKeyUp(back)) controller.MoveBack();
            if (Input.GetKeyUp(left)) controller.MoveLeft();
            if (Input.GetKeyUp(right)) controller.MoveRight();
            if (Input.GetKeyUp(turnLeft)) controller.RotateLeft();
            if (Input.GetKeyUp(turnRight)) controller.RotateRight();
            if (Input.GetKey(run))
            { 
                controller.Run();
            }
            else
            {
                controller.Slow();
            }
            if (Input.GetKeyUp(tab))
            {
                if(!statusOpen)
                {
                    CS_UI.gameObject.SetActive(true);
                    arrowStat.SetActive(true);
                    hIndex = 0;
                    if(h == null)
                    {
                        h = hList[0].GetComponent<BaseChar>();
                    }
                    CS_UI.DisplayCharacter(h);
                    statusOpen = true;
                }
                else
                {
                    CS_UI.gameObject.SetActive(false);
                    arrowStat.SetActive(false);
                    statusOpen = false;
                }
            }
        }
    }

    public void leftClickStatScreen()
    {
        hIndex--;
        if (hIndex < 0)
        {
            hIndex = hList.Length - 1;
        }
        h = hList[hIndex];
        CS_UI.DisplayCharacter(h);
    }

    public void rightClickStatScreen()
    {
        hIndex++;
        if (hIndex >= hList.Length)
        {
            hIndex = 0;
        }
        h = hList[hIndex];
        CS_UI.DisplayCharacter(h);
    }
}
