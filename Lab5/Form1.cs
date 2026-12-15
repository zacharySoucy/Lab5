using System.CodeDom.Compiler;
using System.Diagnostics.Eventing.Reader;
using System.DirectoryServices;
using System.Drawing.Text;
using System.Numerics;

namespace Lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        /* Name:Zachary Soucy
         * Date: December 2026
         * This program rolls one dice or calculates mark stats.
         * Link to your repo in GitHub: github.com/zacharySoucy/Lab5
         * */

        //class-level random object
        Random rand = new Random();

        private void Form1_Load(object sender, EventArgs e)
        {
            //select one roll radiobutton
            radOneRoll.Checked = true;
            //add your name to end of form title

        } // end form load

        private void btnClear_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {

            clearStats();
        }

        private void btnRollDice_Click(object sender, EventArgs e)
        {
            int dice1, dice2;
            //call ftn RollDice, placing returned number into integers
            dice1 = RollDice();
            dice2 = RollDice();
            int total = dice1 + dice2;
            //place integers into labels
            lblDice1.Text = dice1.ToString();
            lblDice2.Text = dice2.ToString();
            // call ftn GetName sending total and returning name

            string rollName = GetName(total);
            //display name in label

        }

        /* Name: ClearOneRoll
        *  Sent: nothing
        *  Return: nothing
        *  Clear the labels */
        private void clear()
        {
            lblDice1.Text = "";
            lblDice2.Text = "";
            lblRollName.Text = "";
        }
        private void clearStats()
        {
            lblPass.Text = "";
            lblFail.Text = "";
            lblAverage.Text = "";
            nudNumber.Value = nudNumber.Minimum;
            lstMarks.Items.Clear();
        }

        /* Name: ClearStats
        *  Sent: nothing
        *  Return: nothing
        *  Reset nud to minimum value, chkbox unselected, 
        *  clear labels and listbox */


        /* Name: RollDice
        * Sent: nothing
        * Return: integer (1-6)
        * Simulates rolling one dice */
        public int RollDice()
        {
            var random = new Random();
            int roll = random.Next(1, 7);
            return roll;

        }

        /* Name: GetName
        * Sent: 1 integer (total of dice1 and dice2) 
        * Return: string (name associated with total) 
        * Finds the name of dice roll based on total.
        * Use a switch statement with one return only
        * Names: 2 = Snake Eyes
        *        3 = Litle Joe
        *        5 = Fever
        *        7 = Most Common
        *        9 = Center Field
        *        11 = Yo-leven
        *        12 = Boxcars
        * Anything else = No special name*/
        private string GetName(int total)
        {
            string rollName;
            switch (total)
            {
                case 2:
                    rollName = "SnakeEyes ";
                    break;
                case 3:
                    rollName = "little Joe";
                    break;
                case 5:
                    rollName = "Fever";
                    break;
                case 7:
                    rollName = "Most Common";
                    break;
                case 9:
                    rollName = "Center Feild";
                    break;
                case 11:
                    rollName = "Yo-leven";
                    break;
                case 12:
                    rollName = "Box cars";
                    break;
                default:
                    rollName = "No special Name";
                    break;
                
            }
            return rollName;
        }
        

        private void btnSwapNumbers_Click(object sender, EventArgs e)
        {
            //call ftn DataPresent twice sending string returning boolean
            string d1 = lblDice1.Text;
            string d2 = lblDice2.Text;
            bool present1 = DataPresent(d1);
            bool present2 = DataPresent(d2);
            //if data present in both labels, call SwapData sending both strings
            if (present1 && present2)
            {
                SwapData(ref d1, ref d2);
                lblDice1.Text = d1;
                lblDice2.Text = d2;
            }
            else
            {
                MessageBox.Show("error: please roll the dice");
            }
            //put data back into labels
            
          
            //if data not present in either label display error msg
        }

        /* Name: DataPresent
        * Sent: string
        * Return: bool (true if data, false if not) 
        * See if string is empty or not*/
        private bool DataPresent(string data)
        {
            if (data == "")
            {
               
                return false;
            }
            else
            {
                return true;
            }


        }

        /* Name: SwapData
        * Sent: 2 strings
        * Return: none 
        * Swaps the memory locations of two strings*/
        private void SwapData(ref string first, ref string second)
        {
            string temp = first;
            first = second;
            second = temp;
            
            
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            //declare variables and array
            int count = (int)nudNumber.Value;
            int[] marks = new int[count];
            int passingCount = 0;
            int failCount = 0;
            //check if seed value
            Random rng = chkSeed.Checked ? new Random((int)nudNumber.Value) : rand;
            //fill array using random number
            lstMarks.Items.Clear();
            for (int i = 0; i < marks.Length; i++)
            {
                marks[i] = rng.Next(0, 101);
                lstMarks.Items.Add(marks[i]);
            }
            //call CalcStats sending and returning data
            double average = CalcStats(marks, ref passingCount, ref failCount);
            //display data sent back in labels - average, pass and fail
            // Format average always showing 2 decimal places 
            lblAverage.Text = average.ToString("F2");
            lblPass.Text = passingCount.ToString();
            lblFail.Text = failCount.ToString();
        } 

        /* Name: CalcStats
        * Sent: array and 2 integers
        * Return: average (double) 
        * Run a foreach loop through the array.
        * Passmark is 60%
        * Calculate average and count how many marks pass and fail
        * The pass and fail values must also get returned for display*/
        private static double CalcStats(int[] marks, ref int passingCount, ref int failCount)
        {
            passingCount = 0;
            failCount = 0;

            if (marks == null || marks.Length == 0)
            {
                return 0.0;
            }

            int total = 0;
            const int passMark = 60;

            foreach (int mark in marks)
            {
                total += mark;
                if (mark >= passMark)
                {
                    passingCount++;
                }
                else
                {
                    failCount++;
                }
            }

            return (double)total / marks.Length;
        }
    }


}
