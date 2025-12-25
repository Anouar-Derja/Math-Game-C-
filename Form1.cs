using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GAME_SCISSOR_WITH_C_.Properties;
using static GAME_SCISSOR_WITH_C_.Form1;

namespace GAME_SCISSOR_WITH_C_
{
    public enum enWinner { Player1 = 1, Computer = 2, Draw = 3 };
    public enum enGameChoice { Stone = 1, Paper = 2, Scissors = 3 };
    public partial class Form1 : Form
    {

        public class StRoundInfo
        {
            public short RoundNumber = 0;          // Round number.
            public enGameChoice Player1Choice = enGameChoice.Stone;     // Player's choice.
            public enGameChoice ComputerChoice = enGameChoice.Stone;    // Computer's choice.
            public enWinner Winner = enWinner.Draw;                // Stores the winner of the round.
            public string WinnerName = string.Empty;              // Stores the winner's name.
        }
        public  class stGameResults
        {
            public short GameRounds = 0;
            public short PlayerWinTimes =0 ;
            public short ComputerWinTimes =0 ;
            public short DrawWinTimes =0 ;
            public enWinner GameWinner;
            public string WinnerName = string.Empty;
        }
        
        public Form1()
        {
            InitializeComponent();
            // Wire up the correct event handler
            rbRock.CheckedChanged += RadioButton_CheckedChangeds;
            rbPAPER.CheckedChanged += RadioButton_CheckedChangeds;
            rbScissor.CheckedChanged += RadioButton_CheckedChangeds;

            rbRock.Checked = true; // Default 
           
        }
        private static readonly Random _random = new Random();
        public int RandomNumber(int from, int to)
        {
            return _random.Next(from,to + 1);
        }
        enGameChoice GetComputerChoice()
        {
            return (enGameChoice)RandomNumber(1, 3);
        }
        public enWinner WhoWonTheRound(StRoundInfo RoundInfo)
        {
            if (RoundInfo.Player1Choice == RoundInfo.ComputerChoice)
            {
                return enWinner.Draw;
            }
            switch (RoundInfo.Player1Choice)
            {
                case enGameChoice.Stone:
                    return (RoundInfo.ComputerChoice == enGameChoice.Paper) ? enWinner.Computer : enWinner.Player1;
                case enGameChoice.Paper:
                    return (RoundInfo.ComputerChoice == enGameChoice.Scissors) ? enWinner.Computer : enWinner.Player1;
                case enGameChoice.Scissors:
                    return (RoundInfo.ComputerChoice == enGameChoice.Stone) ? enWinner.Computer : enWinner.Player1;
                default:
                    throw new ArgumentException("Invalid player choice");
            }

        }
        public enWinner WhoWonTheGame(short Player1WinTimes, short ComputerWinTimes)
        {
            if (Player1WinTimes > ComputerWinTimes)
                return enWinner.Player1;
            if (ComputerWinTimes > Player1WinTimes)
                return enWinner.Computer;
            else return enWinner.Draw;
        }
        public string ChoiceName(enGameChoice Choice)
        {
            string [] arrGameChoices = { "Stone", "Paper", "Scissors" };
            return arrGameChoices[(int)Choice -1 ];
        }

        // Function: WinnerName
        // Purpose: Converts an enWinner enum to a string representation.
        public string WinnerName(enWinner Winner)
        {
            string[] arrWinnerName = { "Player1", "Computer", "No Winner (Draw)" };
            return arrWinnerName[(int)Winner - 1];
        }
        private enGameChoice currentChoice = enGameChoice.Stone; // Default choice

        
        public void PrintResult(StRoundInfo RoundInfo)
        {
            MessageBox.Show($"Round Winner: [{RoundInfo.WinnerName}]",
                "Round Result",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

    
        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (!(sender is RadioButton radio) || !radio.Checked) return;

            if (radio == rbRock)
            {
                currentChoice = enGameChoice.Stone;
                pbPicPlayer.Image = Resource1.ROCK;
            }
            else if (radio == rbPAPER)
            {
                currentChoice = enGameChoice.Paper;
                pbPicPlayer.Image = Resource1.Paper;
            }
            else if (radio == rbScissor)
            {
                currentChoice = enGameChoice.Scissors;
                pbPicPlayer.Image = Resource1.Scissor;
            }
        }
        private readonly Dictionary<enGameChoice, Image> _computerImages = new Dictionary<enGameChoice, Image>
        {
           { enGameChoice.Stone, Resource1.ROCK },
           { enGameChoice.Paper, Resource1.Paper },
           { enGameChoice.Scissors, Resource1.Scissor }
        };
        private int currentRound = 0;
        private int totalRounds = 3;
        private stGameResults gameResults;
        private bool isWaitingForChoice = false;

        public void PlayGame(short HowManyRounds)
        {
            totalRounds = HowManyRounds;
            currentRound = 0;
            gameResults = new stGameResults();
            StartNextRound();
        }

        private void StartNextRound()
        {
            
            currentRound++;
            lblStatus.Text = $"Round {currentRound} of {totalRounds} - Choose your move!";
            isWaitingForChoice = true;

            // Reset UI for new round
            pbPicComputer.Image = null;
            pbPicPlayer.Image= null;
            rbRock.Checked = false;
            rbPAPER.Checked = false;
            rbScissor.Checked = false;
        }
        private void RadioButton_CheckedChangeds(object sender, EventArgs e)
        {
            if (!isWaitingForChoice) return;
            if (!(sender is RadioButton radio) || !radio.Checked) return;

            // Update PLAYER'S image immediately
            if (radio == rbRock)
            {
                currentChoice = enGameChoice.Stone;
                pbPicPlayer.Image = Resource1.ROCK; // Use Properties.Resources
            }
            else if (radio == rbPAPER)
            {
                currentChoice = enGameChoice.Paper;
                pbPicPlayer.Image = Resource1.Paper;
            }
            else if (radio == rbScissor)
            {
                currentChoice = enGameChoice.Scissors;
                pbPicPlayer.Image = Resource1.Scissor;
            }
            // Player has made choice
            isWaitingForChoice = false;

            // Play the round
            StRoundInfo roundInfo = new StRoundInfo
            {
                RoundNumber = (short)currentRound,
                Player1Choice = currentChoice,
                ComputerChoice = GetComputerChoice()
            };

            // Update UI
            pbPicComputer.Image = _computerImages[roundInfo.ComputerChoice];
            roundInfo.Winner = WhoWonTheRound(roundInfo);
            roundInfo.WinnerName = WinnerName(roundInfo.Winner);

            // Update scores
            switch (roundInfo.Winner)
            {
                case enWinner.Player1: gameResults.PlayerWinTimes++; break;
                case enWinner.Computer: gameResults.ComputerWinTimes++; break;
                default: gameResults.DrawWinTimes++; break;
            }

            PrintResult(roundInfo);

            // Check if game over
            if (currentRound >= totalRounds)
            {
                gameResults.GameRounds = (short)totalRounds;
                gameResults.GameWinner = WhoWonTheGame(gameResults.PlayerWinTimes, gameResults.ComputerWinTimes);
                gameResults.WinnerName = WinnerName(gameResults.GameWinner);

                lblFinalWinner.Text = $"Final Winner: {gameResults.WinnerName}";
                lblFinalWinner.Visible = true;
            }
            else
            {
                // Start next round after delay
                Task.Delay(2000).ContinueWith(_ =>
                {
                    this.Invoke((MethodInvoker)delegate { StartNextRound(); });
                });
            }

        }

       

        private void button1_Click_1(object sender, EventArgs e)
        {
            lblFinalWinner.Visible = false;
            PlayGame(3); // Start 3-round game
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        // RadioButton CheckedChanged events


    }
}
