using System;
using System.Collections.Generic;

namespace work5
{
    // 1. Interface ITransaction: กำหนด Method Execute(decimal amount)
    public interface ITransaction
    {
        void Execute(decimal amount);
    }

    // 2. Base Class Account (Abstract)
    public abstract class Account
    {
        public string AccountNumber { get; set; }
        public decimal Balance { get; protected set; }
        public string AccountType { get; set; }

        public abstract void Withdraw(decimal amount);

        public virtual void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("จำนวนเงินต้องมากกว่า 0");
            Balance += amount;
        }
    }

    // 3. Derived Classes
    public class SavingAccount : Account
    {
        public SavingAccount(string number, decimal initialBalance)
        {
            AccountNumber = number;
            Balance = initialBalance;
            AccountType = "Saving";
        }

        // ถอนเงินได้ปกติแต่ห้ามติดลบ
        public override void Withdraw(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("จำนวนเงินต้องมากกว่า 0");
            if (Balance - amount < 0)
                throw new InvalidOperationException("ยอดเงินคงเหลือในบัญชีออมทรัพย์ไม่เพียงพอ");
            Balance -= amount;
        }
    }

    public class FixedAccount : Account
    {
        // มีตัวแปรเก็บจำนวนครั้งที่ถอน
        public int WithdrawCount { get; private set; }

        public FixedAccount(string number, decimal initialBalance)
        {
            AccountNumber = number;
            Balance = initialBalance;
            AccountType = "Fixed";
            WithdrawCount = 0;
        }

        // ถ้าเกินกำหนด (เช่น ถอนเกิน 2 ครั้ง) จะถูกหักค่าธรรมเนียมเพิ่ม
        public override void Withdraw(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("จำนวนเงินต้องมากกว่า 0");
            
            decimal fee = 0;
            // เงื่อนไขสมมติ: ถอนได้ฟรี 2 ครั้ง ครั้งที่ 3 เป็นต้นไปเสีย 50 บาท
            if (WithdrawCount >= 2)
            {
                fee = 50;
            }

            if (Balance - (amount + fee) < 0)
                throw new InvalidOperationException($"ยอดเงินไม่พอหัก (รวมค่าธรรมเนียมการถอน {fee} บาท)");

            Balance -= (amount + fee);
            WithdrawCount++;
        }
    }

    // Classes Implement ITransaction
    public class DepositCommand : ITransaction
    {
        private Account _account;
        public DepositCommand(Account account) { _account = account; }
        public void Execute(decimal amount) { _account.Deposit(amount); }
    }

    public class WithdrawCommand : ITransaction
    {
        private Account _account;
        public WithdrawCommand(Account account) { _account = account; }
        public void Execute(decimal amount) { _account.Withdraw(amount); }
    }

    // Class TransactionHistory เพื่อเก็บประวัติการทำรายการทุกครั้งลงใน List
    public class TransactionHistory
    {
        public DateTime Date { get; set; }
        public string AccountNumber { get; set; }
        public string TransactionType { get; set; }
        public decimal Amount { get; set; }
        public decimal RemainingBalance { get; set; }
    }
}
