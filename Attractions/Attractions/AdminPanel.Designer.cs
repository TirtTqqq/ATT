namespace Attractions
{
    partial class AdminPanel
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnShowTickets = new System.Windows.Forms.Button();
            this.btnShowUsers = new System.Windows.Forms.Button();
            this.btnRab = new System.Windows.Forms.Button();
            this.btnUseTicket = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnCancelTicket = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(20, 20);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(750, 350);
            this.dataGridView1.TabIndex = 0;
            // 
            // btnShowTickets
            // 
            this.btnShowTickets.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(123)))), ((int)(((byte)(45)))), ((int)(((byte)(71)))));
            this.btnShowTickets.FlatAppearance.BorderSize = 0;
            this.btnShowTickets.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowTickets.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnShowTickets.ForeColor = System.Drawing.Color.White;
            this.btnShowTickets.Location = new System.Drawing.Point(20, 390);
            this.btnShowTickets.Name = "btnShowTickets";
            this.btnShowTickets.Size = new System.Drawing.Size(150, 40);
            this.btnShowTickets.TabIndex = 1;
            this.btnShowTickets.Text = "Билеты";
            this.btnShowTickets.UseVisualStyleBackColor = false;
            this.btnShowTickets.Click += new System.EventHandler(this.btnShowTickets_Click);
            // 
            // btnShowUsers
            // 
            this.btnShowUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(123)))), ((int)(((byte)(45)))), ((int)(((byte)(71)))));
            this.btnShowUsers.FlatAppearance.BorderSize = 0;
            this.btnShowUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowUsers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnShowUsers.ForeColor = System.Drawing.Color.White;
            this.btnShowUsers.Location = new System.Drawing.Point(190, 390);
            this.btnShowUsers.Name = "btnShowUsers";
            this.btnShowUsers.Size = new System.Drawing.Size(150, 40);
            this.btnShowUsers.TabIndex = 2;
            this.btnShowUsers.Text = "Пользователи";
            this.btnShowUsers.UseVisualStyleBackColor = false;
            this.btnShowUsers.Click += new System.EventHandler(this.btnShowUsers_Click);
            // 
            // btnRab
            // 
            this.btnRab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(123)))), ((int)(((byte)(45)))), ((int)(((byte)(71)))));
            this.btnRab.FlatAppearance.BorderSize = 0;
            this.btnRab.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRab.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRab.ForeColor = System.Drawing.Color.White;
            this.btnRab.Location = new System.Drawing.Point(360, 390);
            this.btnRab.Name = "btnRab";
            this.btnRab.Size = new System.Drawing.Size(150, 40);
            this.btnRab.TabIndex = 3;
            this.btnRab.Text = "Сотрудники";
            this.btnRab.UseVisualStyleBackColor = false;
            this.btnRab.Click += new System.EventHandler(this.btnRab_Click);
            // 
            // btnUseTicket
            // 
            this.btnUseTicket.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(211)))), ((int)(((byte)(107)))));
            this.btnUseTicket.FlatAppearance.BorderSize = 0;
            this.btnUseTicket.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUseTicket.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnUseTicket.ForeColor = System.Drawing.Color.White;
            this.btnUseTicket.Location = new System.Drawing.Point(530, 390);
            this.btnUseTicket.Name = "btnUseTicket";
            this.btnUseTicket.Size = new System.Drawing.Size(150, 40);
            this.btnUseTicket.TabIndex = 4;
            this.btnUseTicket.Text = "Погасить билет";
            this.btnUseTicket.UseVisualStyleBackColor = false;
            this.btnUseTicket.Click += new System.EventHandler(this.btnCancelTicket_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(20, 450);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(120, 40);
            this.btnBack.TabIndex = 5;
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnCancelTicket
            // 
            this.btnCancelTicket.Location = new System.Drawing.Point(530, 436);
            this.btnCancelTicket.Name = "btnCancelTicket";
            this.btnCancelTicket.Size = new System.Drawing.Size(150, 40);
            this.btnCancelTicket.TabIndex = 6;
            this.btnCancelTicket.Text = "Заблокировать пользователя";
            this.btnCancelTicket.UseVisualStyleBackColor = true;
            this.btnCancelTicket.Click += new System.EventHandler(this.btnBanUser_Click);
            // 
            // AdminPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.btnCancelTicket);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnUseTicket);
            this.Controls.Add(this.btnRab);
            this.Controls.Add(this.btnShowUsers);
            this.Controls.Add(this.btnShowTickets);
            this.Controls.Add(this.dataGridView1);
            this.Name = "AdminPanel";
            this.Text = "AdminPanel";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnShowTickets;
        private System.Windows.Forms.Button btnShowUsers;
        private System.Windows.Forms.Button btnRab;
        private System.Windows.Forms.Button btnUseTicket;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnCancelTicket;
    }
}