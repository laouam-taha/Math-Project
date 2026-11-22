using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Math_Project
{
    public partial class frmFill : Form
    {

        public frmFill()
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


        private void frmFill_Load(object sender, EventArgs e)
        {
            NumOfQuestion = frmMainMenue.SelectedNumberOfQuestions;
            lblQuestionNumber.Text = frmMainMenue.SelectedNumberOfQuestions.ToString();
            lblQuestionLevel.Text = frmMainMenue.QuestionLevel.ToString();
            lblOperation.Text = frmMainMenue.SelectedOperation.ToString();
            lblQuestionType.Text = "Fill The Blank";

            PerfomOperation();
        }

        float RightAnswer = 0;

        public void CheckIfEndOfGame()
        {
            if (NumOfQuestion <= 1) // Ila b9a so'al wa7d w jawb 3lih, salat l-game
            {

                lblQuestionNumber.Text = "0";
                ShowFinalCardResult();
                frmShowResult.Show();
                this.Hide();

                // MessageBox.Show("End Of Game :)", "Finish", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnCheck.Enabled = false;
                return;
            }


            NumOfQuestion--;
            lblQuestionNumber.Text = NumOfQuestion.ToString();

            PerfomOperation();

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

        void CheckUserAnswer()
        {
            float UserAnswer = 0;
            if (float.TryParse(tbPlayerAnswer.Text, out UserAnswer))
            {
                if (UserAnswer == RightAnswer)
                {
                    MessageBox.Show("✅ Correct Perfect!", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UserRightAnswer++;
                }
                else
                {
                    MessageBox.Show("❌ Wrong! Jawab s7i7 hwa: " + RightAnswer, "Result", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    UserWrongAnswer++;
                }
                tbPlayerAnswer.Text = "";
                CheckIfEndOfGame();

            }
            else
            {
                // Ila l-user ktab chi khrb6a (b7al "abc") blast ra9m, l-game ga3ma t-clash!
                MessageBox.Show("Please enter a valid number (e.g. 5 or 4.5)!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            // MultipleChoice.CheckIfEndOfGame();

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


        }
        private void lblN1_Click(object sender, EventArgs e)
        {

        }

        private void lblN2_Click(object sender, EventArgs e)
        {

        }

        private void lblOpType_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            CheckUserAnswer();
        }

        private void lblQuestionNumber_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {

            frmMainMenue frm = new frmMainMenue();
            frm.ShowDialog();
            this.Hide();


        }
    }
}
