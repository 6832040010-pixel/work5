using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace work5
{
    public partial class Form1 : Form
    {
        private List<Account> accounts = new List<Account>();
        private List<TransactionHistory> transactionHistories = new List<TransactionHistory>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // สร้างข้อมูลเริ่มต้น
            accounts.Add(new SavingAccount("SA-001", 5000));
            accounts.Add(new FixedAccount("FA-001", 10000));

            SetupListView();
            SetupGridView();
            RefreshAccounts();
        }

        private void SetupListView()
        {
            listViewAccounts.View = View.Details;
            listViewAccounts.FullRowSelect = true;
            listViewAccounts.Columns.Add("เลขบัญชี", 100);
            listViewAccounts.Columns.Add("ประเภท", 100);
            listViewAccounts.Columns.Add("ยอดเงินคงเหลือ", 150);
        }

        private void SetupGridView()
        {
            dataGridViewHistory.AutoGenerateColumns = false;
            dataGridViewHistory.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Date", HeaderText = "วันเวลา", Width = 150, DefaultCellStyle = new DataGridViewCellStyle { Format = "g" } });
            dataGridViewHistory.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AccountNumber", HeaderText = "เลขบัญชี", Width = 100 });
            dataGridViewHistory.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TransactionType", HeaderText = "ประเภทรายการ", Width = 100 });
            dataGridViewHistory.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Amount", HeaderText = "จำนวนเงิน", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
            dataGridViewHistory.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RemainingBalance", HeaderText = "ยอดคงเหลือ", Width = 150, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
        }

        private void RefreshAccounts()
        {
            listViewAccounts.Items.Clear();
            foreach (var acc in accounts)
            {
                var item = new ListViewItem(acc.AccountNumber);
                item.SubItems.Add(acc.AccountType);
                item.SubItems.Add(acc.Balance.ToString("N2"));
                listViewAccounts.Items.Add(item);
            }
        }

        private void RefreshHistory()
        {
            dataGridViewHistory.DataSource = null;
            dataGridViewHistory.DataSource = transactionHistories.OrderByDescending(t => t.Date).ToList();
        }

        private Account GetSelectedAccount()
        {
            if (listViewAccounts.SelectedItems.Count == 0) return null;
            string accNumber = listViewAccounts.SelectedItems[0].Text;
            return accounts.FirstOrDefault(a => a.AccountNumber == accNumber);
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            PerformTransaction("ฝาก");
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            PerformTransaction("ถอน");
        }

        private void PerformTransaction(string type)
        {
            Account acc = GetSelectedAccount();
            if (acc == null)
            {
                MessageBox.Show("กรุณาเลือกบัญชีในรายการ(ListView)ที่ต้องการทำรายการก่อน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string input = InputBox.Show($"ระบุจำนวนเงินที่ต้องการ{type}:", "ทำรายการ");
            if (string.IsNullOrWhiteSpace(input)) return;

            if (!decimal.TryParse(input, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("จำนวนเงินไม่ถูกต้อง ต้องเป็นตัวเลขมากกว่า 0", "เกิดข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                ITransaction transactionCmd;
                if (type == "ฝาก")
                {
                    transactionCmd = new DepositCommand(acc);
                }
                else
                {
                    transactionCmd = new WithdrawCommand(acc);
                }

                // สั่งประมวลผลผ่าน Interface ITransaction
                transactionCmd.Execute(amount);

                // บันทึกประวัติ
                var history = new TransactionHistory
                {
                    Date = DateTime.Now,
                    AccountNumber = acc.AccountNumber,
                    TransactionType = type,
                    Amount = amount,
                    RemainingBalance = acc.Balance
                };
                transactionHistories.Add(history);

                MessageBox.Show("ทำรายการสำเร็จ", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                RefreshAccounts();
                RefreshHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "เกิดข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // Custom Pop-up สำหรับกรอกจำนวนเงิน
    public static class InputBox
    {
        public static string Show(string prompt, string title, string defaultValue = "")
        {
            Form promptForm = new Form()
            {
                Width = 350,
                Height = 160,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = title,
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false
            };
            Label textLabel = new Label() { Left = 20, Top = 20, Text = prompt, Width = 300 };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 300, Text = defaultValue };
            Button confirmation = new Button() { Text = "ตกลง", Left = 220, Width = 100, Top = 80, DialogResult = DialogResult.OK };
            
            promptForm.Controls.Add(textLabel);
            promptForm.Controls.Add(textBox);
            promptForm.Controls.Add(confirmation);
            promptForm.AcceptButton = confirmation;

            return promptForm.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }
    }
}
