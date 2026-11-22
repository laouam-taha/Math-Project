namespace Math_Project
{
    partial class frmMainMenue
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainMenue));
            this.label1 = new System.Windows.Forms.Label();
            this.gpQuestionLevel = new System.Windows.Forms.GroupBox();
            this.rdMix = new System.Windows.Forms.RadioButton();
            this.rdHard = new System.Windows.Forms.RadioButton();
            this.rdMedium = new System.Windows.Forms.RadioButton();
            this.rdEasy = new System.Windows.Forms.RadioButton();
            this.gbOperation = new System.Windows.Forms.GroupBox();
            this.rdOpMix = new System.Windows.Forms.RadioButton();
            this.rdDivision = new System.Windows.Forms.RadioButton();
            this.rdMultplication = new System.Windows.Forms.RadioButton();
            this.rdSub = new System.Windows.Forms.RadioButton();
            this.rdAdd = new System.Windows.Forms.RadioButton();
            this.gpQuestionType = new System.Windows.Forms.GroupBox();
            this.rdTrueOrFalse = new System.Windows.Forms.RadioButton();
            this.rdFill = new System.Windows.Forms.RadioButton();
            this.rdMultipleChoice = new System.Windows.Forms.RadioButton();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.QuestionNumber = new System.Windows.Forms.NumericUpDown();
            this.btnReset = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.gpQuestionLevel.SuspendLayout();
            this.gbOperation.SuspendLayout();
            this.gpQuestionType.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.QuestionNumber)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.label1.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 28F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkGray;
            this.label1.Location = new System.Drawing.Point(418, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(381, 78);
            this.label1.TabIndex = 0;
            this.label1.Text = "Math Quiz";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // gpQuestionLevel
            // 
            this.gpQuestionLevel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.gpQuestionLevel.Controls.Add(this.rdMix);
            this.gpQuestionLevel.Controls.Add(this.rdHard);
            this.gpQuestionLevel.Controls.Add(this.rdMedium);
            this.gpQuestionLevel.Controls.Add(this.rdEasy);
            this.gpQuestionLevel.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpQuestionLevel.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.gpQuestionLevel.Location = new System.Drawing.Point(158, 160);
            this.gpQuestionLevel.Name = "gpQuestionLevel";
            this.gpQuestionLevel.Size = new System.Drawing.Size(641, 112);
            this.gpQuestionLevel.TabIndex = 1;
            this.gpQuestionLevel.TabStop = false;
            this.gpQuestionLevel.Text = "Question Level";
            // 
            // rdMix
            // 
            this.rdMix.AutoSize = true;
            this.rdMix.ForeColor = System.Drawing.Color.White;
            this.rdMix.Location = new System.Drawing.Point(488, 49);
            this.rdMix.Name = "rdMix";
            this.rdMix.Size = new System.Drawing.Size(90, 38);
            this.rdMix.TabIndex = 3;
            this.rdMix.Text = "Mix";
            this.rdMix.UseVisualStyleBackColor = true;
            // 
            // rdHard
            // 
            this.rdHard.AutoSize = true;
            this.rdHard.ForeColor = System.Drawing.Color.White;
            this.rdHard.Location = new System.Drawing.Point(333, 49);
            this.rdHard.Name = "rdHard";
            this.rdHard.Size = new System.Drawing.Size(108, 38);
            this.rdHard.TabIndex = 2;
            this.rdHard.Text = "Hard";
            this.rdHard.UseVisualStyleBackColor = true;
            // 
            // rdMedium
            // 
            this.rdMedium.AutoSize = true;
            this.rdMedium.ForeColor = System.Drawing.Color.White;
            this.rdMedium.Location = new System.Drawing.Point(156, 49);
            this.rdMedium.Name = "rdMedium";
            this.rdMedium.Size = new System.Drawing.Size(153, 38);
            this.rdMedium.TabIndex = 1;
            this.rdMedium.Text = "Medium";
            this.rdMedium.UseVisualStyleBackColor = true;
            this.rdMedium.CheckedChanged += new System.EventHandler(this.rdMedium_CheckedChanged);
            // 
            // rdEasy
            // 
            this.rdEasy.AutoSize = true;
            this.rdEasy.Checked = true;
            this.rdEasy.ForeColor = System.Drawing.Color.White;
            this.rdEasy.Location = new System.Drawing.Point(15, 49);
            this.rdEasy.Name = "rdEasy";
            this.rdEasy.Size = new System.Drawing.Size(104, 38);
            this.rdEasy.TabIndex = 0;
            this.rdEasy.TabStop = true;
            this.rdEasy.Tag = "ql1";
            this.rdEasy.Text = "Easy";
            this.rdEasy.UseVisualStyleBackColor = true;
            this.rdEasy.CheckedChanged += new System.EventHandler(this.rdEasy_CheckedChanged);
            // 
            // gbOperation
            // 
            this.gbOperation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.gbOperation.Controls.Add(this.rdOpMix);
            this.gbOperation.Controls.Add(this.rdDivision);
            this.gbOperation.Controls.Add(this.rdMultplication);
            this.gbOperation.Controls.Add(this.rdSub);
            this.gbOperation.Controls.Add(this.rdAdd);
            this.gbOperation.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbOperation.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.gbOperation.Location = new System.Drawing.Point(899, 160);
            this.gbOperation.Name = "gbOperation";
            this.gbOperation.Size = new System.Drawing.Size(311, 347);
            this.gbOperation.TabIndex = 4;
            this.gbOperation.TabStop = false;
            this.gbOperation.Text = "Operation";
            // 
            // rdOpMix
            // 
            this.rdOpMix.AutoSize = true;
            this.rdOpMix.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdOpMix.ForeColor = System.Drawing.Color.White;
            this.rdOpMix.Location = new System.Drawing.Point(15, 275);
            this.rdOpMix.Name = "rdOpMix";
            this.rdOpMix.Size = new System.Drawing.Size(90, 38);
            this.rdOpMix.TabIndex = 4;
            this.rdOpMix.Tag = "5";
            this.rdOpMix.Text = "Mix";
            this.rdOpMix.UseVisualStyleBackColor = true;
            // 
            // rdDivision
            // 
            this.rdDivision.AutoSize = true;
            this.rdDivision.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdDivision.ForeColor = System.Drawing.Color.White;
            this.rdDivision.Location = new System.Drawing.Point(15, 216);
            this.rdDivision.Name = "rdDivision";
            this.rdDivision.Size = new System.Drawing.Size(150, 38);
            this.rdDivision.TabIndex = 3;
            this.rdDivision.Tag = "4";
            this.rdDivision.Text = "Division";
            this.rdDivision.UseVisualStyleBackColor = true;
            // 
            // rdMultplication
            // 
            this.rdMultplication.AutoSize = true;
            this.rdMultplication.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdMultplication.ForeColor = System.Drawing.Color.White;
            this.rdMultplication.Location = new System.Drawing.Point(15, 160);
            this.rdMultplication.Name = "rdMultplication";
            this.rdMultplication.Size = new System.Drawing.Size(232, 38);
            this.rdMultplication.TabIndex = 2;
            this.rdMultplication.Tag = "3";
            this.rdMultplication.Text = "Multiplication";
            this.rdMultplication.UseVisualStyleBackColor = true;
            // 
            // rdSub
            // 
            this.rdSub.AutoSize = true;
            this.rdSub.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdSub.ForeColor = System.Drawing.Color.White;
            this.rdSub.Location = new System.Drawing.Point(15, 103);
            this.rdSub.Name = "rdSub";
            this.rdSub.Size = new System.Drawing.Size(219, 38);
            this.rdSub.TabIndex = 1;
            this.rdSub.Tag = "2";
            this.rdSub.Text = "Substraction";
            this.rdSub.UseVisualStyleBackColor = true;
            this.rdSub.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
            // 
            // rdAdd
            // 
            this.rdAdd.AutoSize = true;
            this.rdAdd.Checked = true;
            this.rdAdd.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdAdd.ForeColor = System.Drawing.Color.White;
            this.rdAdd.Location = new System.Drawing.Point(15, 49);
            this.rdAdd.Name = "rdAdd";
            this.rdAdd.Size = new System.Drawing.Size(158, 38);
            this.rdAdd.TabIndex = 0;
            this.rdAdd.TabStop = true;
            this.rdAdd.Tag = "1";
            this.rdAdd.Text = "Addition";
            this.rdAdd.UseVisualStyleBackColor = true;
            // 
            // gpQuestionType
            // 
            this.gpQuestionType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.gpQuestionType.Controls.Add(this.rdTrueOrFalse);
            this.gpQuestionType.Controls.Add(this.rdFill);
            this.gpQuestionType.Controls.Add(this.rdMultipleChoice);
            this.gpQuestionType.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpQuestionType.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.gpQuestionType.Location = new System.Drawing.Point(158, 320);
            this.gpQuestionType.Name = "gpQuestionType";
            this.gpQuestionType.Size = new System.Drawing.Size(641, 112);
            this.gpQuestionType.TabIndex = 4;
            this.gpQuestionType.TabStop = false;
            this.gpQuestionType.Text = "Question Type";
            // 
            // rdTrueOrFalse
            // 
            this.rdTrueOrFalse.AutoSize = true;
            this.rdTrueOrFalse.ForeColor = System.Drawing.Color.White;
            this.rdTrueOrFalse.Location = new System.Drawing.Point(419, 56);
            this.rdTrueOrFalse.Name = "rdTrueOrFalse";
            this.rdTrueOrFalse.Size = new System.Drawing.Size(192, 38);
            this.rdTrueOrFalse.TabIndex = 2;
            this.rdTrueOrFalse.Text = "True/False";
            this.rdTrueOrFalse.UseVisualStyleBackColor = true;
            // 
            // rdFill
            // 
            this.rdFill.AutoSize = true;
            this.rdFill.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdFill.ForeColor = System.Drawing.Color.White;
            this.rdFill.Location = new System.Drawing.Point(299, 56);
            this.rdFill.Name = "rdFill";
            this.rdFill.Size = new System.Drawing.Size(80, 38);
            this.rdFill.TabIndex = 1;
            this.rdFill.Text = "Fill";
            this.rdFill.UseVisualStyleBackColor = true;
            // 
            // rdMultipleChoice
            // 
            this.rdMultipleChoice.AutoSize = true;
            this.rdMultipleChoice.Checked = true;
            this.rdMultipleChoice.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdMultipleChoice.ForeColor = System.Drawing.Color.White;
            this.rdMultipleChoice.Location = new System.Drawing.Point(15, 56);
            this.rdMultipleChoice.Name = "rdMultipleChoice";
            this.rdMultipleChoice.Size = new System.Drawing.Size(256, 38);
            this.rdMultipleChoice.TabIndex = 0;
            this.rdMultipleChoice.TabStop = true;
            this.rdMultipleChoice.Text = "Multiple Choice";
            this.rdMultipleChoice.UseVisualStyleBackColor = true;
            // 
            // btnStart
            // 
            this.btnStart.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStart.Location = new System.Drawing.Point(431, 479);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(147, 53);
            this.btnStart.TabIndex = 7;
            this.btnStart.Text = "START";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(1031, 540);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(147, 49);
            this.btnExit.TabIndex = 8;
            this.btnExit.Text = "EXIT";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(653, 460);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(198, 29);
            this.label3.TabIndex = 11;
            this.label3.Text = "Question Number";
            // 
            // QuestionNumber
            // 
            this.QuestionNumber.Location = new System.Drawing.Point(685, 504);
            this.QuestionNumber.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.QuestionNumber.Name = "QuestionNumber";
            this.QuestionNumber.Size = new System.Drawing.Size(120, 26);
            this.QuestionNumber.TabIndex = 12;
            this.QuestionNumber.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(158, 491);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(119, 40);
            this.btnReset.TabIndex = 13;
            this.btnReset.Text = "RESET";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(153, 450);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(154, 29);
            this.label2.TabIndex = 14;
            this.label2.Text = "Reset Setting";
            // 
            // frmMainMenue
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(1256, 621);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.QuestionNumber);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.gpQuestionType);
            this.Controls.Add(this.gbOperation);
            this.Controls.Add(this.gpQuestionLevel);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmMainMenue";
            this.Text = "Math Game";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gpQuestionLevel.ResumeLayout(false);
            this.gpQuestionLevel.PerformLayout();
            this.gbOperation.ResumeLayout(false);
            this.gbOperation.PerformLayout();
            this.gpQuestionType.ResumeLayout(false);
            this.gpQuestionType.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.QuestionNumber)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gpQuestionLevel;
        private System.Windows.Forms.RadioButton rdEasy;
        private System.Windows.Forms.RadioButton rdMedium;
        private System.Windows.Forms.RadioButton rdMix;
        private System.Windows.Forms.RadioButton rdHard;
        private System.Windows.Forms.GroupBox gbOperation;
        private System.Windows.Forms.RadioButton rdSub;
        private System.Windows.Forms.RadioButton rdAdd;
        private System.Windows.Forms.RadioButton rdMultplication;
        private System.Windows.Forms.RadioButton rdDivision;
        private System.Windows.Forms.RadioButton rdOpMix;
        private System.Windows.Forms.GroupBox gpQuestionType;
        private System.Windows.Forms.RadioButton rdTrueOrFalse;
        private System.Windows.Forms.RadioButton rdMultipleChoice;
        private System.Windows.Forms.RadioButton rdFill;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown QuestionNumber;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label label2;
    }
}

