using System;
using System.Windows.Forms;


namespace Math_Project
{
    public partial class frmMainMenue : Form
    {


        public frmMainMenue()
        {
            InitializeComponent();
        }

        public static string QuestionLevel = "Mix";
        public static string SelectedOperation = "Mix"; // <-- Zid had l-gter hna
        public static string SelectedQuestionType = "Multiple Choice";
        public static int SelectedNumberOfQuestions = 1; // <-- Zid had variable static hna
        public static char OperationName = '+';
        private Random _Rand = new Random();
        frmShowResult frmShowResult = new frmShowResult();



       


        public int PerfomOperationByRandomOperation(int Num1, int Num2)
        {
            int RandOperation = RandomNumber(1, 4);

            switch (RandOperation)
            {
                case 1:
                    return Num1 + Num2;
                case 2:
                    return Num2 - Num1;
                case 3:
                    return Num1 * Num2;
                case 4:
                    return Num2 / Num1;
                default:
                    return Num1 + Num2;
            }

        }

        char NumberToCharOperation(int Number)
        {
            switch (Number)
            {
                case 1:
                    return '+'; // Addition

                case 2:
                    return '-'; // Subtraction

                case 3:
                    return '*'; // Multiplication

                case 4:
                    return '/'; // Division

                default:
                    return '+'; // Valeur par défaut ila tra chi khata
            }
        }


        public int GetOperationByNumber()
        {
            if (rdEasy.Checked)
            {
                return 1;
            }
            else if (rdMedium.Checked)
            {
                return 2;
            }
            else if (rdHard.Checked)
            {
                return 3;
            }
            return 4;//mix


        }

        char GenerateRandomOperation()
        {
            int RandOp = RandomNumber(1, 4);
            return NumberToCharOperation(RandOp);



        }


        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        int RandomNumber(int From, int To)
        {
            Random rand = new Random();
            return rand.Next(From, To + 1);

        }

        public int GetNumberByQuestionLevel()
        {


            if (QuestionLevel == "Easy")
            {
                return frmQuestionLevel.GetEasyNumber();
            }
            else if (QuestionLevel == "Medium")
            {
                return frmQuestionLevel.GetMediumNumber();
            }
            else if (QuestionLevel == "Hard")
            {
                return frmQuestionLevel.GetHardNumber();
            }

            return frmQuestionLevel.GetMixNumber(_Rand.Next(1, 4));

        }
        public int CalculatOperation(int Num1, int Num2)
        {
            //int Num1 = GetNumberByQuestionLevel();
            //int Num2 = GetNumberByQuestionLevel();

            if (rdAdd.Checked)
            {
                return Num1 + Num2;
            }
            if (rdMultplication.Checked)
            {
                return Num1 * Num2;
            }

            if (rdSub.Checked)
            {
                return Num1 - Num2;
            }

            if (rdDivision.Checked)
            {
                return Num1 / Num2;
            }


            return PerfomOperationByRandomOperation(Num1, Num2);

        }

        public void SetOperationCharByName()
        {
            if (rdAdd.Checked)
                OperationName = '+';
            else if (rdSub.Checked)
                OperationName = '-';
            else if (rdMultplication.Checked)
                OperationName = '*';
            else if (rdDivision.Checked)
                OperationName = '/';
            else
                OperationName = GenerateRandomOperation(); // '?' kat3ni Mix
            //
        }

        private void Form1_Load(object sender, EventArgs e)
        {


        }



        void SetQuestionType()
        {
            if (rdMultipleChoice.Checked)
            {
                frmMultipleChoice multipleChoice = new frmMultipleChoice();
                multipleChoice.Show();
                this.Hide();
            }
            else if (rdFill.Checked)
            {
                frmFill fill = new frmFill();
                fill.Show();
                this.Hide();

            }
            else
            {
                frmTrueOrFalse TrueOrFalse = new frmTrueOrFalse();
                TrueOrFalse.Show();
                this.Hide(); //hide hna wla tmma
            }


        }

        public void SetNameOfQuestionLevel()
        {
            if (rdEasy.Checked) QuestionLevel = "Easy";
            else if (rdMedium.Checked) QuestionLevel = "Medium";
            else if (rdHard.Checked) QuestionLevel = "Hard";
            else QuestionLevel = "Mix";
        }

        public void SetNameOfSelectedOperation()
        {
            if (rdAdd.Checked) SelectedOperation = "Addition";
            else if (rdSub.Checked) SelectedOperation = "Subtraction";
            else if (rdMultplication.Checked) SelectedOperation = "Multiplication";
            else if (rdDivision.Checked) SelectedOperation = "Division";
            else SelectedOperation = "Mix"; // Ila khtar Mix
        }

        public void SetNameOfQuestionType()
        {
            if (rdMultipleChoice.Checked) SelectedQuestionType = "Multiple Choice";
            else if (rdFill.Checked) SelectedQuestionType = "Fill";
            else if (rdTrueOrFalse.Checked) SelectedQuestionType = "True/False";

        }

        // 7yed static mn hna
        public decimal GetNumberOfQuestion()
        {
            return QuestionNumber.Value;

        }



        private void btnStart_Click(object sender, EventArgs e)
        {

            SelectedNumberOfQuestions = (int)QuestionNumber.Value;

            SetNameOfQuestionLevel();
            SetNameOfSelectedOperation();
            SetNameOfQuestionType();
            SetOperationCharByName();

            SetQuestionType();

        }

        private void rdEasy_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdMedium_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            rdAdd.Checked = true;
            rdEasy.Checked = true;
            rdMultipleChoice.Checked = true;
            QuestionNumber.Value = 1;
        }
    }
}
