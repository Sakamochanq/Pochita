using System.Windows.Forms;
using Zipper_Man.utils;
using System;
using System.IO;
using System.Reflection;
using System.Drawing;
using System.Diagnostics;

namespace Zipper_Man
{
    public partial class Source : Form
    {
        public Source()
        {
            InitializeComponent();

            SelectCodeBox.Items.Add("UTF-8");
            SelectCodeBox.Items.Add("Shift-JIS");
            SelectCodeBox.Items.Add("EUC-JP");

            SelectCodeBox.SelectedIndex = 0;

            // ドラッグ&ドロップイベント登録
            SelectZipBox.DragEnter += SelectZipBox_DragEnter;
            SelectZipBox.DragDrop += SelectZipBox_DragDrop;

            //Assembly情報からバージョンの取得
            string version = Assembly.GetExecutingAssembly().GetName().Version.ToString();
            this.Text = $"ZIPPER MAN   |   Sakamochanq   v{version}";
        }

        string title = "Zipper Man";

        private void SelectZipButton_Click(object sender, EventArgs e)
        {
            using(var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    SelectZipBox.Text = fbd.SelectedPath;
                }
            }
        }

        private void SelectFolderButton_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    SelectExFolderBox.Text = fbd.SelectedPath;
                }
            }
        }

        private void ExtractButton_Click(object sender, System.EventArgs e)
        {
            zip zip = new zip();

            string zipFolder = SelectZipBox.Text;
            string extractFolder = SelectExFolderBox.Text;
            string code = SelectCodeBox.SelectedItem.ToString();

            Application.DoEvents();

            try
            {
                // 進捗バーの初期化と更新
                zip.Extract(zipFolder, extractFolder, code, (current, total) =>
                {
                    progressBar1.Maximum = total;
                    progressBar1.Value = current;

                    // UIの更新
                    Application.DoEvents();
                });

                MessageBox.Show("Extract Successfully!", title, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void NewButton_Click(object sender, EventArgs e)
        {
            SelectExFolderBox.Text = null;
            SelectZipBox.Text = null;
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ZIPの入ったフォルダを選択
        private void SelectButton1_Click(object sender, EventArgs e)
        {
            SelectZipButton_Click(sender, e);
        }

        // 解凍先のフォルダを選択
        private void SelectButton2_Click(object sender, EventArgs e)
        {
            SelectFolderButton_Click(sender, e);
        }

        // SelectZipBoxへのドラッグエンター処理
        private void SelectZipBox_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                // フォルダのみを許可
                if (files.Length > 0 && Directory.Exists(files[0]))
                {
                    e.Effect = DragDropEffects.Copy;
                }
                else
                {
                    e.Effect = DragDropEffects.None;
                }
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        // SelectZipBoxへのドロップ処理
        private void SelectZipBox_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                    if (files.Length > 0)
                    {
                        string path = files[0];
                        // フォルダが存在する場合のみ設定
                        if (System.IO.Directory.Exists(path))
                        {
                            SelectZipBox.Text = path;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show( ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void TopMostButton_Click(object sender, EventArgs e)
        {
            if(TopMostButton.Checked)
            {
                this.TopMost = true;
            }
            else
            {
                this.TopMost = false;
            }
        }

        private void ThemeLightButton_Click(object sender, EventArgs e)
        {
            if(ThemeLightButton.Checked)
            {
                this.BackColor = Color.White;
                this.ForeColor = Color.Black;

                ThemeDarkButton.Checked = false;
                ThemeSystemButton.Checked = false;
            }
            else
            {
                this.BackColor = SystemColors.Control;
                this.ForeColor = SystemColors.ControlText;
            }
        }

        private void ThemeDarkButton_Click(object sender, EventArgs e)
        {
            if (ThemeDarkButton.Checked)
            {
                this.BackColor = Color.FromArgb(45, 45, 48);
                this.ForeColor = Color.White;

                ThemeLightButton.Checked = false;
                ThemeSystemButton.Checked = false;
            }
            else
            {
                this.BackColor = SystemColors.Control;
                this.ForeColor = SystemColors.ControlText;
            }
        }

        private void ThemeSystemButton_Click(object sender, EventArgs e)
        {
            if (ThemeSystemButton.Checked)
            {
                this.BackColor = SystemColors.Control;
                this.ForeColor = SystemColors.ControlText;

                ThemeLightButton.Checked = false;
                ThemeDarkButton.Checked = false;
            }
            else
            {
                this.BackColor = SystemColors.Control;
                this.ForeColor = SystemColors.ControlText;
            }
        }

        private void SetDesktopPathButton_Click(object sender, EventArgs e)
        {
            // 任意の環境のデスクトップパスを取得
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            this.SelectExFolderBox.Text = desktopPath;
        }

        private void OpenExtractFolderButton_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(SelectExFolderBox.Text))
            {
                Process.Start("explorer.exe", SelectExFolderBox.Text);
            }
            else
            {
                MessageBox.Show("展開先のフォルダをセットして下さい。", title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
