namespace Zipper_Man
{
    partial class Source
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.ファイルFToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.NewButton = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.SelectZipButton = new System.Windows.Forms.ToolStripMenuItem();
            this.SelectFolderButton = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.ExitButton = new System.Windows.Forms.ToolStripMenuItem();
            this.表示VToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.TopMostButton = new System.Windows.Forms.ToolStripMenuItem();
            this.テーマToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ThemeLightButton = new System.Windows.Forms.ToolStripMenuItem();
            this.ThemeDarkButton = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
            this.ThemeSystemButton = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label4 = new System.Windows.Forms.Label();
            this.SelectButton2 = new System.Windows.Forms.Button();
            this.SelectButton1 = new System.Windows.Forms.Button();
            this.SelectCodeBox = new System.Windows.Forms.ComboBox();
            this.ExtractButton = new System.Windows.Forms.Button();
            this.SelectExFolderBox = new System.Windows.Forms.TextBox();
            this.SelectZipBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label5 = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.フォルダFToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.SetDesktopPathButton = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripSeparator();
            this.OpenExtractFolderButton = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ファイルFToolStripMenuItem,
            this.表示VToolStripMenuItem,
            this.フォルダFToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(539, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // ファイルFToolStripMenuItem
            // 
            this.ファイルFToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.NewButton,
            this.toolStripMenuItem1,
            this.SelectZipButton,
            this.SelectFolderButton,
            this.toolStripMenuItem2,
            this.ExitButton});
            this.ファイルFToolStripMenuItem.Name = "ファイルFToolStripMenuItem";
            this.ファイルFToolStripMenuItem.Size = new System.Drawing.Size(73, 20);
            this.ファイルFToolStripMenuItem.Text = "展開（&E）";
            // 
            // NewButton
            // 
            this.NewButton.Name = "NewButton";
            this.NewButton.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.N)));
            this.NewButton.Size = new System.Drawing.Size(240, 22);
            this.NewButton.Text = "新規作成";
            this.NewButton.Click += new System.EventHandler(this.NewButton_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(237, 6);
            // 
            // SelectZipButton
            // 
            this.SelectZipButton.Name = "SelectZipButton";
            this.SelectZipButton.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.SelectZipButton.Size = new System.Drawing.Size(240, 22);
            this.SelectZipButton.Text = "ZIPの入ったフォルダを選択";
            this.SelectZipButton.Click += new System.EventHandler(this.SelectZipButton_Click);
            // 
            // SelectFolderButton
            // 
            this.SelectFolderButton.Name = "SelectFolderButton";
            this.SelectFolderButton.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.O)));
            this.SelectFolderButton.Size = new System.Drawing.Size(240, 22);
            this.SelectFolderButton.Text = "展開先を選択";
            this.SelectFolderButton.Click += new System.EventHandler(this.SelectFolderButton_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(237, 6);
            // 
            // ExitButton
            // 
            this.ExitButton.Name = "ExitButton";
            this.ExitButton.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.ExitButton.Size = new System.Drawing.Size(240, 22);
            this.ExitButton.Text = "終了";
            this.ExitButton.Click += new System.EventHandler(this.ExitButton_Click);
            // 
            // 表示VToolStripMenuItem
            // 
            this.表示VToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TopMostButton,
            this.テーマToolStripMenuItem});
            this.表示VToolStripMenuItem.Name = "表示VToolStripMenuItem";
            this.表示VToolStripMenuItem.Size = new System.Drawing.Size(74, 20);
            this.表示VToolStripMenuItem.Text = "表示（&V）";
            // 
            // TopMostButton
            // 
            this.TopMostButton.CheckOnClick = true;
            this.TopMostButton.Name = "TopMostButton";
            this.TopMostButton.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt) 
            | System.Windows.Forms.Keys.V)));
            this.TopMostButton.Size = new System.Drawing.Size(197, 22);
            this.TopMostButton.Text = "最前面表示";
            this.TopMostButton.Click += new System.EventHandler(this.TopMostButton_Click);
            // 
            // テーマToolStripMenuItem
            // 
            this.テーマToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ThemeLightButton,
            this.ThemeDarkButton,
            this.toolStripMenuItem3,
            this.ThemeSystemButton});
            this.テーマToolStripMenuItem.Name = "テーマToolStripMenuItem";
            this.テーマToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
            this.テーマToolStripMenuItem.Text = "テーマ";
            // 
            // ThemeLightButton
            // 
            this.ThemeLightButton.CheckOnClick = true;
            this.ThemeLightButton.Name = "ThemeLightButton";
            this.ThemeLightButton.Size = new System.Drawing.Size(141, 22);
            this.ThemeLightButton.Text = "ライト（&L）";
            this.ThemeLightButton.Click += new System.EventHandler(this.ThemeLightButton_Click);
            // 
            // ThemeDarkButton
            // 
            this.ThemeDarkButton.CheckOnClick = true;
            this.ThemeDarkButton.Name = "ThemeDarkButton";
            this.ThemeDarkButton.Size = new System.Drawing.Size(141, 22);
            this.ThemeDarkButton.Text = "ダーク（&D）";
            this.ThemeDarkButton.Click += new System.EventHandler(this.ThemeDarkButton_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(138, 6);
            // 
            // ThemeSystemButton
            // 
            this.ThemeSystemButton.CheckOnClick = true;
            this.ThemeSystemButton.Name = "ThemeSystemButton";
            this.ThemeSystemButton.Size = new System.Drawing.Size(141, 22);
            this.ThemeSystemButton.Text = "システム（&S）";
            this.ThemeSystemButton.Click += new System.EventHandler(this.ThemeSystemButton_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(12, 37);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(515, 242);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.SelectButton2);
            this.tabPage1.Controls.Add(this.SelectButton1);
            this.tabPage1.Controls.Add(this.SelectCodeBox);
            this.tabPage1.Controls.Add(this.ExtractButton);
            this.tabPage1.Controls.Add(this.SelectExFolderBox);
            this.tabPage1.Controls.Add(this.SelectZipBox);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(507, 216);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "展開";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label4.Location = new System.Drawing.Point(36, 180);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(141, 12);
            this.label4.TabIndex = 5;
            this.label4.Text = "※ 一般的に UTF-8 を使用";
            // 
            // SelectButton2
            // 
            this.SelectButton2.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.SelectButton2.Font = new System.Drawing.Font("MS UI Gothic", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.SelectButton2.Location = new System.Drawing.Point(445, 100);
            this.SelectButton2.Name = "SelectButton2";
            this.SelectButton2.Size = new System.Drawing.Size(38, 27);
            this.SelectButton2.TabIndex = 4;
            this.SelectButton2.Text = "...";
            this.SelectButton2.UseVisualStyleBackColor = true;
            this.SelectButton2.Click += new System.EventHandler(this.SelectButton2_Click);
            // 
            // SelectButton1
            // 
            this.SelectButton1.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.SelectButton1.Font = new System.Drawing.Font("MS UI Gothic", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.SelectButton1.Location = new System.Drawing.Point(445, 45);
            this.SelectButton1.Name = "SelectButton1";
            this.SelectButton1.Size = new System.Drawing.Size(38, 27);
            this.SelectButton1.TabIndex = 4;
            this.SelectButton1.Text = "...";
            this.SelectButton1.UseVisualStyleBackColor = true;
            this.SelectButton1.Click += new System.EventHandler(this.SelectButton1_Click);
            // 
            // SelectCodeBox
            // 
            this.SelectCodeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.SelectCodeBox.FormattingEnabled = true;
            this.SelectCodeBox.Location = new System.Drawing.Point(147, 149);
            this.SelectCodeBox.Name = "SelectCodeBox";
            this.SelectCodeBox.Size = new System.Drawing.Size(121, 20);
            this.SelectCodeBox.TabIndex = 3;
            // 
            // ExtractButton
            // 
            this.ExtractButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.ExtractButton.Location = new System.Drawing.Point(359, 150);
            this.ExtractButton.Name = "ExtractButton";
            this.ExtractButton.Size = new System.Drawing.Size(124, 42);
            this.ExtractButton.TabIndex = 2;
            this.ExtractButton.Text = "すべて展開 （&A）";
            this.ExtractButton.UseVisualStyleBackColor = true;
            this.ExtractButton.Click += new System.EventHandler(this.ExtractButton_Click);
            // 
            // SelectExFolderBox
            // 
            this.SelectExFolderBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SelectExFolderBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.SelectExFolderBox.Location = new System.Drawing.Point(34, 103);
            this.SelectExFolderBox.Name = "SelectExFolderBox";
            this.SelectExFolderBox.ReadOnly = true;
            this.SelectExFolderBox.Size = new System.Drawing.Size(391, 19);
            this.SelectExFolderBox.TabIndex = 1;
            // 
            // SelectZipBox
            // 
            this.SelectZipBox.AllowDrop = true;
            this.SelectZipBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SelectZipBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.SelectZipBox.Location = new System.Drawing.Point(34, 48);
            this.SelectZipBox.Name = "SelectZipBox";
            this.SelectZipBox.ReadOnly = true;
            this.SelectZipBox.Size = new System.Drawing.Size(391, 19);
            this.SelectZipBox.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MS UI Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label2.Location = new System.Drawing.Point(31, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "展開先 :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("MS UI Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label3.Location = new System.Drawing.Point(35, 153);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "文字コードの指定：";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS UI Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label1.Location = new System.Drawing.Point(31, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "ZIPの入ったフォルダ :";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(507, 216);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "圧縮";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("MS UI Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label5.Location = new System.Drawing.Point(32, 26);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(93, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "Coming Soon";
            // 
            // progressBar1
            // 
            this.progressBar1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.progressBar1.Location = new System.Drawing.Point(0, 293);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(539, 10);
            this.progressBar1.TabIndex = 6;
            // 
            // フォルダFToolStripMenuItem
            // 
            this.フォルダFToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SetDesktopPathButton,
            this.toolStripMenuItem4,
            this.OpenExtractFolderButton});
            this.フォルダFToolStripMenuItem.Name = "フォルダFToolStripMenuItem";
            this.フォルダFToolStripMenuItem.Size = new System.Drawing.Size(84, 20);
            this.フォルダFToolStripMenuItem.Text = "フォルダ（&F）";
            // 
            // SetDesktopPathButton
            // 
            this.SetDesktopPathButton.Name = "SetDesktopPathButton";
            this.SetDesktopPathButton.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.D)));
            this.SetDesktopPathButton.Size = new System.Drawing.Size(277, 22);
            this.SetDesktopPathButton.Text = "展開先をデスクトップに設定";
            this.SetDesktopPathButton.Click += new System.EventHandler(this.SetDesktopPathButton_Click);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(251, 6);
            // 
            // OpenExtractFolderButton
            // 
            this.OpenExtractFolderButton.Name = "OpenExtractFolderButton";
            this.OpenExtractFolderButton.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.F)));
            this.OpenExtractFolderButton.Size = new System.Drawing.Size(254, 22);
            this.OpenExtractFolderButton.Text = "展開先のフォルダを開く";
            this.OpenExtractFolderButton.Click += new System.EventHandler(this.OpenExtractFolderButton_Click);
            // 
            // Source
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(539, 303);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.progressBar1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "Source";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ZIPPER MAN   |   Sakamochanq";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ファイルFToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem NewButton;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem SelectZipButton;
        private System.Windows.Forms.ToolStripMenuItem SelectFolderButton;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem ExitButton;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button ExtractButton;
        private System.Windows.Forms.TextBox SelectExFolderBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox SelectZipBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox SelectCodeBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button SelectButton2;
        private System.Windows.Forms.Button SelectButton1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.ToolStripMenuItem 表示VToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem TopMostButton;
        private System.Windows.Forms.ToolStripMenuItem テーマToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ThemeLightButton;
        private System.Windows.Forms.ToolStripMenuItem ThemeDarkButton;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem ThemeSystemButton;
        private System.Windows.Forms.ToolStripMenuItem フォルダFToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem SetDesktopPathButton;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem OpenExtractFolderButton;
    }
}

