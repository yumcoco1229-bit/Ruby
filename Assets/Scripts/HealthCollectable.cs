using UnityEngine;

public class HealthCollectable : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        //Debug.Log("triggerと接触" + other);
        RubyController rubyCon = other.GetComponent<RubyController>();
        if (rubyCon != null)
        {
            if(rubyCon.health == rubyCon.maxHealth){ return; }
            rubyCon.ChangeHealth(1);
            Destroy(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
