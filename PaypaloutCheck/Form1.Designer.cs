namespace PaypaloutCheck
{
    partial class Form1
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
            this.button1 = new System.Windows.Forms.Button();
            this.txtItemAction = new System.Windows.Forms.TextBox();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.btnTestConnection = new System.Windows.Forms.Button();
            this.btnStartTimmer = new System.Windows.Forms.Button();
            this.btnStopTimmer = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtMemberViewId = new System.Windows.Forms.TextBox();
            this.txtItemId = new System.Windows.Forms.TextBox();
            this.BtnCancelPayout = new System.Windows.Forms.Button();
            this.txtCancelResult = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(525, 188);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(229, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "checkResult";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtItemAction
            // 
            this.txtItemAction.Location = new System.Drawing.Point(12, 92);
            this.txtItemAction.Name = "txtItemAction";
            this.txtItemAction.Size = new System.Drawing.Size(742, 22);
            this.txtItemAction.TabIndex = 1;
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(12, 299);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.Size = new System.Drawing.Size(718, 296);
            this.txtResult.TabIndex = 2;
            // 
            // btnTestConnection
            // 
            this.btnTestConnection.Location = new System.Drawing.Point(525, 32);
            this.btnTestConnection.Name = "btnTestConnection";
            this.btnTestConnection.Size = new System.Drawing.Size(229, 23);
            this.btnTestConnection.TabIndex = 3;
            this.btnTestConnection.Text = "Test Exec";
            this.btnTestConnection.UseVisualStyleBackColor = true;
            this.btnTestConnection.Click += new System.EventHandler(this.btnTestConnection_Click);
            // 
            // btnStartTimmer
            // 
            this.btnStartTimmer.Location = new System.Drawing.Point(36, 43);
            this.btnStartTimmer.Name = "btnStartTimmer";
            this.btnStartTimmer.Size = new System.Drawing.Size(160, 23);
            this.btnStartTimmer.TabIndex = 4;
            this.btnStartTimmer.Text = "Start Timmer";
            this.btnStartTimmer.UseVisualStyleBackColor = true;
            this.btnStartTimmer.Click += new System.EventHandler(this.btnStartTimmer_Click);
            // 
            // btnStopTimmer
            // 
            this.btnStopTimmer.Location = new System.Drawing.Point(236, 43);
            this.btnStopTimmer.Name = "btnStopTimmer";
            this.btnStopTimmer.Size = new System.Drawing.Size(160, 23);
            this.btnStopTimmer.TabIndex = 5;
            this.btnStopTimmer.Text = "Stop Timmer";
            this.btnStopTimmer.UseVisualStyleBackColor = true;
            this.btnStopTimmer.Click += new System.EventHandler(this.btnStopTimmer_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel1.Controls.Add(this.txtCancelResult);
            this.panel1.Controls.Add(this.BtnCancelPayout);
            this.panel1.Controls.Add(this.txtItemId);
            this.panel1.Controls.Add(this.txtMemberViewId);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(815, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(421, 583);
            this.panel1.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(130, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cancel Transaction";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 66);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "MemberViewId";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 113);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "ItemId";
            // 
            // txtMemberViewId
            // 
            this.txtMemberViewId.Location = new System.Drawing.Point(185, 61);
            this.txtMemberViewId.Name = "txtMemberViewId";
            this.txtMemberViewId.Size = new System.Drawing.Size(213, 22);
            this.txtMemberViewId.TabIndex = 3;
            // 
            // txtItemId
            // 
            this.txtItemId.Location = new System.Drawing.Point(185, 113);
            this.txtItemId.Name = "txtItemId";
            this.txtItemId.Size = new System.Drawing.Size(213, 22);
            this.txtItemId.TabIndex = 5;
            // 
            // BtnCancelPayout
            // 
            this.BtnCancelPayout.Location = new System.Drawing.Point(185, 167);
            this.BtnCancelPayout.Name = "BtnCancelPayout";
            this.BtnCancelPayout.Size = new System.Drawing.Size(177, 23);
            this.BtnCancelPayout.TabIndex = 6;
            this.BtnCancelPayout.Text = "Cancel Payout";
            this.BtnCancelPayout.UseVisualStyleBackColor = true;
            this.BtnCancelPayout.Click += new System.EventHandler(this.BtnCancelPayout_Click);
            // 
            // txtCancelResult
            // 
            this.txtCancelResult.Location = new System.Drawing.Point(24, 287);
            this.txtCancelResult.Multiline = true;
            this.txtCancelResult.Name = "txtCancelResult";
            this.txtCancelResult.Size = new System.Drawing.Size(374, 280);
            this.txtCancelResult.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1248, 607);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnStopTimmer);
            this.Controls.Add(this.btnStartTimmer);
            this.Controls.Add(this.btnTestConnection);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.txtItemAction);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtItemAction;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnTestConnection;
        private System.Windows.Forms.Button btnStartTimmer;
        private System.Windows.Forms.Button btnStopTimmer;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button BtnCancelPayout;
        private System.Windows.Forms.TextBox txtItemId;
        private System.Windows.Forms.TextBox txtMemberViewId;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCancelResult;
    }
}

