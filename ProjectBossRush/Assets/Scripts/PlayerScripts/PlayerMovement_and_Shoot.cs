using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement_and_Shoot : MonoBehaviour
{
    Vector2 mousePos;
    Transform playerPos;
    public float maxMoveSpeed;
    public GameObject ball;

    //movement tracker
    bool isMoving = false;
    Vector2 moveToPosition;

    //shooting
    float timeBetweenAttacks;
    public float attacksPerSecond;
    bool calculateAttackSpeed = true;



    void Start()
    {
        //get the initial player position
        playerPos = transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (calculateAttackSpeed)
        {
            //to see how much time needs to pass between each shot, we take the easy to see calculation (how many shots per second) and devide it by 1 second
            //it is in update because the attacks per second will probably change as the level goes on
            timeBetweenAttacks = 1 / attacksPerSecond;
            calculateAttackSpeed = false;
        }
        

        //getting mouse position
        mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        //if the time between attacks is above 0 start counting it down
        if (timeBetweenAttacks > 0)
        {
            trackShootingCooldown();
        }

        if (Mouse.current.leftButton.isPressed)
        {
            // stop moving, even if the shot is still on cooldown
            isMoving = false;

            //if the time between attacks is at or below 0, shoot
            if (timeBetweenAttacks <= 0)
            {
                shoot();
            }
        }
        else if (Mouse.current.rightButton.wasPressedThisFrame) //this could be an option to either have it so you can hold to move or need to spam click
        {
            moveToPosition = mousePos; //sets the move to position
            isMoving = true; //set player moving to true
        }

        if (isMoving) //if the player is moving call player movement. This is so it doesnt call all the time in update
        {
            playerMovement();
        }
    }

    void shoot()
    {
        //
        Transform enemy = null;
        Vector2 aimPoint = mousePos;

        //if the player is pressing the a key (for automatic aim)
        if (Keyboard.current.aKey.isPressed) 
        {
            enemy = findClosestEnemy(); //does the calculation to find closest enemy
            if (enemy == null) return; // no enemies, so don't shoot
            aimPoint = enemy.position;
        }
        //spawns the bullet
        GameObject bullet = Instantiate(ball, playerPos.position, Quaternion.identity);
        //gets the bullets script
        BulletBehaviour bulletScript = bullet.GetComponent<BulletBehaviour>();
        //sets the direction to be the aimpoint (which is either mousePos or the enemy position) 
        bulletScript.direction = (aimPoint - (Vector2)playerPos.position).normalized;
        //sets the target to be enemy. Target is a transform so the bullet will follow them
        bulletScript.target = enemy; // stays null for mouse shots

        //reset the time between attacks
        timeBetweenAttacks = 1 / attacksPerSecond;
    }

    Transform findClosestEnemy() //returns the transform of the closest enemy
    {
        Transform closest = null;
        float closestDistance = Mathf.Infinity;

        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy")) //the enemies must have the label Enemy in thier tag
        {
            float distance = Vector2.Distance(playerPos.position, enemy.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = enemy.transform;
            }
        }

        return closest;
    }

    public void playerMovement()
    {
        //uses movetowards so they cant glitch through places
        playerPos.position = Vector2.MoveTowards(playerPos.position, moveToPosition, maxMoveSpeed * Time.deltaTime);
    }

    public void trackShootingCooldown()
    {
        timeBetweenAttacks -= Time.deltaTime;
    }
}
