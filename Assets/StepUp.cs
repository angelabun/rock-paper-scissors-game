using UnityEngine;
using TMPro;

//each player starts with 15 health each 
public class StepUp : MonoBehaviour
{

    //health for player one and player 2
    public int p1HP = 15;
    public int p2HP = 15;
    
    //what each player picks 
    public string p1Choice = "";
    public string p2Choice = "";
    
    //create the GameText in unity
    public TMP_Text gameText;
    void Start()
    {
        // text that occurs at the start of the game
        gameText.text = "Player 1: Please press R,P,S. Player 2: Please press 1,2,3";

    }

    // Update is called once per frame
    void Update()
    {
        //if the health of each player is zero, game is over and stop running all code after this line.
        if (p1HP <= 0 || p2HP <= 0)
        {
            return;  
        }
        //Rock = R, Paper = P; Scissors = S;
        //Input.GetKeyDown() = input checks the keys you press on the keyboard
        // GetKeyDown() checks if you press the key down this frame
        //KeyCode.R = name unity uses for R keyboard key
        if (Input.GetKeyDown(KeyCode.R)) 
        {
            p1Choice = "rock"; //if player 1 presses, save p1Choice as rock
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            p1Choice = "paper";
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            p1Choice = "scissors";
        }
        
        // 1 = Rock, 2 = Paper, 3 = Scissors
        //KeyCode.Alpha1 = key 1 on my keyboard
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            p2Choice = "rock"; // if player 2 presses 1, save p2Choice as rock
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            p2Choice = "paper";
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            p2Choice = "scissors";
        }
        
        //if p1Choice AND p2Choice is not empty (has rock, paper, scissor)
        if (p1Choice != "" && p2Choice != "")
        {
            CompareChoices(); //does everything in the CompareChoice() function I made
        }
        
        UpdateGameMessage(); //does everything in the UpdateGameMessage() function I made
    }

    void CompareChoices()
    {
        if (p1Choice == p2Choice)
        {
            //if both player's choices are same nothing happens 
        }
        else if ((p1Choice == "rock" && p2Choice == "scissors") || (p1Choice == "paper" && p2Choice == "rock") ||
                 (p1Choice == "scissors" && p2Choice == "paper")) //these are all the conditions when player 1 wins
        {
            p2HP = p2HP - 1; //subtract 1 HP from player 2 everytime player 1 wins
        }
        else //if player 2 wins and player 1 loses
        {
            p1HP = p1HP - 1; //subtract 1 HP from player 1 everytime player 2 wins
        }
        //clear both player's choices to start for the next round
        p1Choice = "";
        p2Choice = "";
    }

    void UpdateGameMessage()
    {
        if (p1HP <= 0) //player 2 wins when player 1's HP is 0 or lower
        {
            gameText.text = "Player 2 is the winner!";
        }
        else if (p2HP <= 0) // player 1 wins when player 2's HP is 0 or lower
        {
            gameText.text = "Player 1 is the winner!";
        }
        else //if no one is lost, print HP of both players
        {
            gameText.text = "Player 1's Health Points: " + p1HP + "\nPlayer 2's Health Points: " + p2HP;
        }
    }
}
