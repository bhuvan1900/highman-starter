using UnityEngine;

public class scriptspawn : MonoBehaviour
{
    //GAME ASSETS MADE FOR 1920X 1080 
    //CHARACTERS ARE IP OF GW, ART CREATED BY ME

    //HOW TO PLAY
    //DODGE THE ULTRAMATINES USING ARROW KEYS/ WASD! YOU ONLY HAVE ONE LIFE!
    //COLLECT SHARDS!- COLLECTING 3 WILL SPAWN MAGNUS THE RED WHO WILL PROTECT YOU FROM THE ULTRAMARINES FOR A BRIEF TIME!

    //variables
    public GameObject putumhere;
    public float timer;
    public float timepassedfromlastspawn;
   // public ahriman ahri2;


    // Update is called once per frame
    void Update()
    {
        //if a certain real time passed from the last spawn, spawn and then set the timer to 0
        timer += Time.deltaTime;

        if (timer > timepassedfromlastspawn)
        {
            spawnum();
            timer = 0f;
        }
    }
    void spawnum()
    {

        //spawn pos is a random pos within range (on top of play area) 
        float randomer = Random.Range(-7f, 7f);
        Vector3 spawnPosition = new Vector3(randomer, transform.position.y, 0f);

        //instantiate prefab
        GameObject newum = Instantiate(putumhere, spawnPosition, Quaternion.identity);

        //get the ultramarines script, put ahriman in the box, destroy the ultramarine after 5 seconds
       // ultramarines um = newum.GetComponent<ultramarines>();
      //  if (um != null)
     //   {
       //     um.ahri = ahri2;
       // }
        Destroy(newum, 5f);
    }
}
