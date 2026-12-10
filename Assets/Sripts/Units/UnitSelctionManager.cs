using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class UnitSelctionManager : MonoBehaviour
{
    public static UnitSelctionManager instance { get; set; }
    Camera cam;

    public LayerMask clickable;
    public LayerMask ground;
    public LayerMask attackable;
    public GameObject groundMarker;
    public bool attackCursorVisible;


    //Creation de liste ppur les unitées, une pour toutes les unitées
    //une autre pour les unitées selctionées
    public List<GameObject> allUnits =  new List<GameObject>();
    public List<GameObject> unitSelected =  new List<GameObject>();




    private void Awake()
    {
        if (instance != null && instance != this)
        {

            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }


    private void Start()
    {
        cam = Camera.main;


    }


    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            //Creer un raycast partant de la camera vers le sol
            //si le player appuie sur clique gauche
            RaycastHit hit;
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);


            //Si le raycast a touché une zone clickable 
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, clickable))
            {
                if (Input.GetKey(KeyCode.LeftShift))
                {

                    MultiSelect(hit.collider.gameObject);
                }
                else
                {
                    //lance la methode qui gere la selcction du gameobject touché par le raycast
                    SelectByClicking(hit.collider.gameObject);
                }

            }
            else
            {

                //Si le raycast ne touche pas une zone clickable
                if (!Input.GetKey(KeyCode.LeftShift))
                {

                    DeselectAll();
                }




            }
        }



        if (Input.GetMouseButtonDown(1) && unitSelected.Count >0)
        {
            RaycastHit hit;
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out hit, Mathf.Infinity, ground))
            {
                groundMarker.transform.position = hit.point + new Vector3(0,0.01f, 0);

                groundMarker.SetActive(false);
                groundMarker.SetActive(true);
            }
        }

        // attack la target
        if (unitSelected.Count >0)
        {
            RaycastHit hit;
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);


            //ici les condition detecte si le raycast a toucher une unitée attackable
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, attackable))
            {
                Debug.Log("ennemy here");

                attackCursorVisible = true;



                if (Input.GetMouseButtonDown(1))
                {
                    Transform target = hit.transform;

                    foreach (GameObject unit in unitSelected)
                    {

                        if (unit.GetComponent<AttackController>())
                        {
                            unit.GetComponent<AttackController>().targetToAttack = target;

                        }
                    }

                }
            }
            else
            {

                attackCursorVisible=false;
            }
        }

    }


    //methode permetant de selectionner plusieurs unitées
    private void MultiSelect(GameObject unit)
    {

        //si la liste unitSelected ne contient pas l'unité choisis
        //elle le rajoute a la liste et active son mouvement
        if (unitSelected.Contains(unit) == false)
        {
            unitSelected.Add(unit);
            SelectUnit(unit, true);

        }
        else
        {
            SelectUnit(unit, false);
            unitSelected.Remove(unit);

        }
    }


    public void DeselectAll()
    {
        // si cette methode est appellée on desactive le mouvement des 
        //unitées dans la liste unitSelected avant de clear la liste
        foreach (var unit in unitSelected)
        {
            SelectUnit(unit, false);

        }
        groundMarker.SetActive(false);
        unitSelected.Clear();

    }


    //Methode qui ajoute une unitée selectioner a la list unitSelected
    private void SelectByClicking(GameObject unit)
    {
        DeselectAll();

        unitSelected.Add(unit);
        SelectUnit(unit, true);
    }


    //methode quia active ou non le script de mouvement des unitées
    private void EnableUnitMouvement(GameObject unit, bool move)
    {
        //active le mouvement des unitées si l'entree de la methode est true
        unit.GetComponent<UnitMouvement>().enabled = move;
    }


    public void TriggerIndicator(GameObject unit, bool isVisible)
    {

        //Rend l'indicateur de selection visible 
        unit.transform.GetChild(0).gameObject.SetActive(isVisible);

    }

    internal void DragSelect(GameObject unit)
    {
       if(unitSelected.Contains(unit) == false)
        {
            unitSelected.Add(unit);
            SelectUnit(unit, true);

        }
    }


    private void SelectUnit(GameObject unit, bool isSelected)
    {
        TriggerIndicator(unit, isSelected);
        EnableUnitMouvement(unit, isSelected);
    }
}
