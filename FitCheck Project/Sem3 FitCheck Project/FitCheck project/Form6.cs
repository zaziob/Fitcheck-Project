using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Media;

namespace FitCheck_project
{
   
    public partial class Form6 : Form
    {
        SoundPlayer _soundplayer = new SoundPlayer(@"C:\Users\marwa\source\repos\FitCheck project\FitCheck project\Resources\mixkit-retro-game-notification-212.wav");
        int correctAnswer;
        int questionNumber = 1;
        int score;
        int percentage;
        int totalQuestions;
        public Form6()
        {
            InitializeComponent();
            askQuestion(questionNumber);

            totalQuestions = 8;
        }

        private void checkanswerevent(object sender, EventArgs e)
        {
            _soundplayer.Play();
            var senderObject = (Button)sender;

            int buttonTag = Convert.ToInt32(senderObject.Tag);

            if (buttonTag == correctAnswer)
            {
                score++;
            }

            if (questionNumber == totalQuestions)
            {
                // work out the percentage

                percentage = (int)Math.Round((double)(score * 100) / totalQuestions);

                MessageBox.Show(
                    "Quiz Ended!" + Environment.NewLine +
                    "You have answered " + score + " questions correctly." + Environment.NewLine +
                    "Your total percentage is " + percentage + "%" + Environment.NewLine +
                    "Click OK to play again", "FitCheck"
                    );

                score = 0;
                questionNumber = 0;
                askQuestion(questionNumber);

            }

            questionNumber++;
            askQuestion(questionNumber);
        }
        private void askQuestion(int qnum)
        {

            switch (qnum)
            {
                case 1:
                    label1.Text = "Which of the following are considered unhealthy fats? ";
                    button1.Text = "Polyunsaturated";
                    button2.Text = "Polysaccharides";
                    button3.Text = "Saturated and Trans";
                    button4.Text = "None of the above";
                    correctAnswer = 3;
                    break;
                case 2:
                    label1.Text = "Which of the following foods is a source of calcium? ";
                    button1.Text = "Milk";
                    button2.Text = "Brocoli";
                    button3.Text = "Spinach";
                    button4.Text = "All of the above";
                    correctAnswer = 4;
                    break;
                case 3:

                    label1.Text = "Which of the following foods are a good source of Vitamin D? ";
                    button1.Text = "Swordfish";
                    button2.Text = "Dark leafy greens";
                    button3.Text = "Citrus fruits";
                    button4.Text = "Whole grains";
                    correctAnswer = 1;
                    break;
                case 4:

                    label1.Text = "Carrots are high in vitamin: ";
                    button1.Text = "A";
                    button2.Text = "D";
                    button3.Text = "C";
                    button4.Text = "E";
                    correctAnswer = 1;
                    break;
                case 5:

                    label1.Text = "Which of the following is an example of a healthy breakfast: ";
                    button1.Text = "Cereals";
                    button2.Text = "A muffin";
                    button3.Text = "Oatmeal with a piece of fruit";
                    button4.Text = "It is best to skip breakfast ";
                    correctAnswer = 3;
                    break;
                case 6:
                    label1.Text = "This fruit has soft fuzz on its skin. It is high in fiber, vitamin E and C, and potassium.";
                    button1.Text = "Apple";
                    button2.Text = "Peach";
                    button3.Text = "Apricot";
                    button4.Text = "Strawberry";
                    correctAnswer = 2;
                    break;
                case 7:
                    label1.Text = "Foods like pizza and burger are rich in:";
                    button1.Text = "Carbohydrates";
                    button2.Text = "Vitamins";
                    button3.Text = "Proteins";
                    button4.Text = "Minerals";
                    correctAnswer = 1;
                    break;
                case 8:
                    label1.Text = "The percentage of water in the human body is: ";
                    button1.Text = "40";
                    button2.Text = "75";
                    button3.Text = "80";
                    button4.Text = "60";
                    correctAnswer = 4;
                    break;



            }
        }

        private void Add_Click(object sender, EventArgs e)
        {
            _soundplayer.Play();
            this.Close();
        }
    }
}
