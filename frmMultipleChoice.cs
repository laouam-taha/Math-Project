using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Math_Project
{
    public partial class frmMultipleChoice : Form
    {
        public frmMultipleChoice()
        {
            InitializeComponent();
        }

        frmMainMenue Player1 = new frmMainMenue();
        private Random _rand = new Random();
        frmShowResult frmShowResult = new frmShowResult();
        int NumOfQuestion = 0;
        char _currentOperation = '+'; // class level
        int UserRightAnswer = 0;
        int UserWrongAnswer = 0;

        public char CurrentOperation
        {
            get { return _currentOperation; }
            set { _currentOperation = value; }
        }

        //new katvreat form jdida f memeoir ram
        //new chi 7aja jdida makntch mojoda f memoir



        static public String QuestionType = "";


        public string NameOfQuestionLevel
        {
            get { return lblQuestionLevel.Text; }
            set { lblQuestionLevel.Text = value; }

        }
        private void Form2_Load(object sender, EventArgs e)
        {
            NumOfQuestion = frmMainMenue.SelectedNumberOfQuestions; // ← هنا تحددها ✅

            lblOperation.Text = frmMainMenue.OperationName.ToString();
            lblQuestionNumber.Text = frmMainMenue.SelectedNumberOfQuestions.ToString();
            lblQuestionLevel.Text = frmMainMenue.QuestionLevel.ToString();
            lblOperation.Text = frmMainMenue.SelectedOperation.ToString();
            lblQuestionType.Text = frmMainMenue.SelectedQuestionType.ToString();


            PerfomOperation();

        }





        public float GetRightAnswerSelectedOption(int Num1, int Num2)
        {
            switch (frmMainMenue.SelectedOperation)
            {
                case "Addition":
                    _currentOperation = '+'; // class level
                    return RightAnswer = Num1 + Num2;
                    break;
                case "Subtraction":
                    _currentOperation = '-';
                    return RightAnswer = Num1 - Num2;
                    break;
                case "Multiplication":
                    _currentOperation = '*';
                    return RightAnswer = Num1 * Num2;
                    break;
                case "Division":
                    _currentOperation = '/';
                    return (float)Math.Round((float)Num1 / Num2, 2);
                    break;
                case "Mix":
                    int op = _rand.Next(1, 5); // ← 1, 2, 3, 4
                    if (op == 1) { _currentOperation = '+'; return RightAnswer = Num1 + Num2; }
                    else if (op == 2) { _currentOperation = '-'; return RightAnswer = Num1 - Num2; }
                    else if (op == 3) { _currentOperation = '*'; return RightAnswer = Num1 * Num2; }
                    else
                    {
                        _currentOperation = '/';
                        return RightAnswer = (float)Math.Round((float)Num1 / Num2, 2);
                    }
                    //break;
            }
            return RightAnswer;

        }

        public float RightAnswer = 0;


        void GenerateQuizOption(int Num1, int Num2)

        {


            RightAnswer = GetRightAnswerSelectedOption(Num1, Num2);

            List<float> ListAnswer = new List<float>();
            ListAnswer.Add(RightAnswer);

            while (ListAnswer.Count < 4)
            {
                int offset = frmQuestionLevel.RandomNumber(1, 20);
                if (_rand.Next(2) == 0)
                    offset = -offset;
                float WrongAnswer = RightAnswer + offset;

                if (WrongAnswer != RightAnswer && !ListAnswer.Contains(WrongAnswer))
                    ListAnswer.Add(WrongAnswer);
            }

            ListAnswer = ListAnswer.OrderBy(x => _rand.Next()).ToList();

            rd1.Text = ListAnswer[0].ToString();
            rd2.Text = ListAnswer[1].ToString();
            rd3.Text = ListAnswer[2].ToString();
            rd4.Text = ListAnswer[3].ToString();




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


                //  MessageBox.Show("End Of Game :)", "Finish", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnCheck.Enabled = false;
                return;
            }


            NumOfQuestion--;
            lblQuestionNumber.Text = NumOfQuestion.ToString();

            rd1.Checked = false;
            rd2.Checked = false;
            rd3.Checked = false;
            rd4.Checked = false;
            btnCheck.Enabled = false; // Ma-ikhdemch check 7ta i-cochy jdid
            btnNext.Enabled = false;

            PerfomOperation();


        }



        void PerfomOperation()
        {



            int Num1 = Player1.GetNumberByQuestionLevel();
            int Num2 = Player1.GetNumberByQuestionLevel();

            lblN1.Text = Num1.ToString();
            lblN2.Text = Num2.ToString();


            GenerateQuizOption(Num1, Num2);
            lblOpType.Text = _currentOperation.ToString();


            //char Get OperationName


        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void lblQuestionNumber_Click(object sender, EventArgs e)
        {


        }

        private void rd1_CheckedChanged(object sender, EventArgs e)
        {
            btnCheck.Enabled = true;

        }

        private void rd2_CheckedChanged(object sender, EventArgs e)
        {
            btnCheck.Enabled = true;

        }

        private void rd3_CheckedChanged(object sender, EventArgs e)
        {
            btnCheck.Enabled = true;

        }

        private void rd4_CheckedChanged(object sender, EventArgs e)
        {
            btnCheck.Enabled = true;

        }

        void CheckResult()
        {
            string SelectedAnswer = "";
            if (rd1.Checked)
                SelectedAnswer = rd1.Text;
            else if (rd2.Checked)
                SelectedAnswer = rd2.Text;
            else if (rd3.Checked)
                SelectedAnswer = rd3.Text;
            else if (rd4.Checked)
                SelectedAnswer = rd4.Text;

            if (SelectedAnswer == RightAnswer.ToString())
            {
                MessageBox.Show("✅ Correct!");
                UserRightAnswer++;
            }
            else
            {
                MessageBox.Show("❌ Wrong! Jawab s7i7 hwa: " + RightAnswer);
                UserWrongAnswer++;
            }


            CheckIfEndOfGame(); // ← بدل PerfomOperation() الليكانت هنا


        }
        private void btnCheck_Click(object sender, EventArgs e)
        {
            CheckResult();

        }

        private void btnCheck_MouseClick(object sender, MouseEventArgs e)
        {


        }


        private void btnNext_Click(object sender, EventArgs e)
        {

            //GenerateFormByNumberOfQuestion();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {

            frmMainMenue frm = new frmMainMenue();
            frm.ShowDialog();
            this.Hide();

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
