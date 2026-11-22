using System;
using System.Windows.Forms;

namespace Math_Project
{
    public partial class frmQuestionLevel : Form
    {
        public frmQuestionLevel()
        {
            InitializeComponent();
        }

        private static readonly Random rand = new Random();

        public static int RandomNumber(int From, int To)
        {
            //Random rand = new Random();
            return rand.Next(From, To + 1);

        }
        static public int GetEasyNumber()
        {
            return RandomNumber(1, 10);
        }

        static public int GetMediumNumber()
        {
            return RandomNumber(20, 50);
        }

        static public int GetHardNumber()
        {
            return RandomNumber(51, 150);
        }

        static public int GetMixNumber(int Num)
        {
            int Number = 0;
            switch(Num)
            {
                case 1:
                  return  Number= GetEasyNumber();
                    break;
                case 2:
                   return Number= GetMediumNumber();
                    break;
                default:
                   return Number= GetHardNumber();
                    break;
            }
          // return Number;
        }
        private void frmQuestionLevel_Load(object sender, EventArgs e)
        {

        }
    }
}
