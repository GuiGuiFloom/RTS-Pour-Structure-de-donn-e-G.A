using UnityEngine;

public class Units : MonoBehaviour
{



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //A chaque fois qu'une unitée est instantier elle est ajoute a la liste allUnits
        UnitSelctionManager.instance.allUnits.Add(gameObject);
    }

    private void OnDestroy()
    {
        //Si l'unitée est deStruite elle s'enleve de la liste allUnits
        UnitSelctionManager.instance.allUnits.Remove(gameObject);
    }

}
