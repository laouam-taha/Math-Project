using System;
using System.Drawing;
using System.Windows.Forms;

namespace Math_Project
{
    public partial class frmTrueOrFalse : Form
    {
        public frmTrueOrFalse()
        {
            InitializeComponent();
        }

        frmMainMenue Player1 = new frmMainMenue();
        frmMultipleChoice MultipleChoice = new frmMultipleChoice();
        frmShowResult frmShowResult = new frmShowResult();
        int NumOfQuestion = 0;
        char CurrentOp = '+';
        int UserRightAnswer = 0;
        int UserWrongAnswer = 0;

        bool IsRightAnswer = false;

        private void frmTrueOrFalse_Load(object sender, EventArgs e)
        {
            NumOfQuestion = frmMainMenue.SelectedNumberOfQuestions;
            lblQuestionNumber.Text = frmMainMenue.SelectedNumberOfQuestions.ToString();
            lblQuestionLevel.Text = frmMainMenue.QuestionLevel.ToString();
            lblOperation.Text = frmMainMenue.SelectedOperation.ToString();
            lblQuestionType.Text = "True / False";
            PerfomOperation();
        }
        float RightAnswer = 0;

        void ShowAnswerResult()
        {
            rdTrue.BackColor = Color.Transparent;
            rdFalse.BackColor = Color.Transparent;

            RadioButton CorrectRadioButton = IsRightAnswer ? rdTrue : rdFalse;
            RadioButton WrongRadioButton = IsRightAnswer ? rdFalse : rdTrue;


            if (rdTrue.Checked)
            {
                if (IsRightAnswer == true)
                {
                    rdTrue.BackColor = Color.Green;
                    UserRightAnswer++;
                }
                else
                {
                    rdTrue.BackColor = Color.Red;
                    rdFalse.BackColor = Color.Green;
                    UserWrongAnswer++;
                }
            }
            else if (rdFalse.Checked)
            {
                if (IsRightAnswer == false)
                {
                    rdFalse.BackColor = Color.Green;
                    UserWrongAnswer++;
                }
                else
                {
                    // ❌ User khtar False walakin s-so'al True
                    rdFalse.BackColor = Color.Red;
                    rdTrue.BackColor = Color.Green; // Affichi lih l-jawab s7i7 f l-khdar
                    UserRightAnswer++;
                }
            }
            else
            {
                // Ila l-user klicha Check bla ma i-khtar 7ta 7aja completely
                MessageBox.Show("Please select True or False first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //hna kan endi lmochkil kan khani n7yd chek..
            // CheckIfEndOfGame();
        }
        void PerfomOperation()
        {

            int Num1 = Player1.GetNumberByQuestionLevel();
            int Num2 = Player1.GetNumberByQuestionLevel();

            lblN1.Text = Num1.ToString();
            lblN2.Text = Num2.ToString();

            RightAnswer = MultipleChoice.GetRightAnswerSelectedOption(Num1, Num2);
            CurrentOp = MultipleChoice.CurrentOperation;
            lblOpType.Text = CurrentOp.ToString();

            DisplayQuestionAnswer();

        }

        void CheckIsPassOrFail()
        {
            if (UserWrongAnswer == UserRightAnswer)
            {
                frmShowResult.lblResult.Text = "Draw";
            }
            else if (UserRightAnswer > UserWrongAnswer)
            {
                frmShowResult.lblResult.Text = "Pass";
            }
            else
            {
                frmShowResult.lblResult.Text = "Fail";
            }
        }
        public void ShowFinalCardResult()
        {

            CheckIsPassOrFail();
            frmShowResult.lblQuestionNumber.Text = frmMainMenue.QuestionLevel.ToString();
            frmShowResult.lblQuestionLevel.Text = frmMainMenue.QuestionLevel.ToString();
            frmShowResult.lblQuestionType.Text = frmMainMenue.SelectedQuestionType.ToString();
            frmShowResult.lblOperation.Text = frmMainMenue.SelectedOperation.ToString();
            frmShowResult.lblRightAnswer.Text = UserRightAnswer.ToString();
            frmShowResult.lblWrongAnswer.Text = UserWrongAnswer.ToString();


        }

        public void CheckIfEndOfGame()
        {
            if (NumOfQuestion <= 1) // Ila b9a so'al wa7d w jawb 3lih, salat l-game
            {
                lblQuestionNumber.Text = "0";

                ShowFinalCardResult();
                frmShowResult.Show();
                this.Hide();
                btnCheck.Enabled = false;
                return;
            }


            NumOfQuestion--;
            lblQuestionNumber.Text = NumOfQuestion.ToString();

            PerfomOperation();

        }

        void DisplayQuestionAnswer()
        {

            int Rand = 0;
            int RandAnswer = 0;
            Rand = frmQuestionLevel.RandomNumber(1, 2);
            RandAnswer = frmQuestionLevel.RandomNumber(1, 20);
            float WrongAnswer = RightAnswer + RandAnswer;

            if (Rand == 1)
            {
                //lbl.txt=wrono
                lblAnswer.Text = WrongAnswer.ToString();
                IsRightAnswer = false;
            }
            else
            {
                lblAnswer.Text = RightAnswer.ToString();
                IsRightAnswer = true;
                //not answer
            }




        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            ShowAnswerResult();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            rdTrue.BackColor = Color.Transparent;
            rdFalse.BackColor = Color.Transparent;
            rdTrue.Checked = true;
            CheckIfEndOfGame();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {

            frmMainMenue frm = new frmMainMenue();
            frm.Show();
            this.Hide();

        }
    }
}
