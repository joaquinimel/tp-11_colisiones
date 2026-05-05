using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractibleAreaScripts : MonoBehaviour
{

    public ScoreUIManager scoreUIManager;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

void OnCollisionEnter(Collision col)
{
if(col.gameObject.CompareTag("Pickable"))
        {
         Destroy(col.gameObject);
         scoreUIManager.AddPointAndUpdateScore();
        }
    }
}
