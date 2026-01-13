using System;
using System.Windows.Forms;

namespace WinFormword
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Event เมื่อคลิกปุ่ม "แยกชื่อ-สกุล"
        private void btnSplit_Click(object sender, EventArgs e)
        {
            string strName = txtFullName.Text; 

            // เรียกใช้ผ่าน Constructor (ทำงานแยกชื่ออัตโนมัติ)
            personName p = new personName(strName);

            // แสดงผลลัพธ์ออกทาง TextBox 
            txtTitle.Text = p.title;     
            txtFirstName.Text = p.firstName; 
            txtLastName.Text = p.lastName;   
        }
    }

     
    public class personName
    {
        //  Field สำหรับเก็บข้อมูลภายใน
        private string _fullname, _title, _fname, _lname;

        //  Property สำหรับ Get/Set
        public string fullName
        {
            get { return _fullname; }
            set { _fullname = value; }
        }

        public string title => _title;
        public string firstName => _fname;
        public string lastName => _lname;

       
        // Constructor ว่าง
        public personName() { }

        //  Constructor ที่รับค่าชื่อเต็มแล้วสั่งแยกทันที
        public personName(string name)
        {
            this._fullname = name;
            splitName(name); // เรียกใช้ Method สำหรับแยกชื่อ
        }

        // Method สำหรับแยกชื่อ (Overload)
        public void splitName()
        {
            splitName(this._fullname);
        }

        public void splitName(string nameToSplit)
        {
            if (string.IsNullOrWhiteSpace(nameToSplit)) return;

            string temp = nameToSplit.Trim();
            _title = ""; _fname = ""; _lname = "";

            //  หาคำนำหน้าปกติ
            string[] commonTitles = { "นาย", "นาง", "นางสาว", "เด็กชาย", "เด็กหญิง" };
            foreach (string t in commonTitles)
            {
                if (temp.StartsWith(t))
                {
                    _title = t;
                    temp = temp.Substring(t.Length).Trim();
                    break;
                }
            }

            // [.] ให้แยกถึงจุดตัวสุดท้าย
            if (string.IsNullOrEmpty(_title))
            {
                int lastDotIndex = temp.LastIndexOf('.');
                if (lastDotIndex != -1)
                {
                    _title = temp.Substring(0, lastDotIndex + 1).Trim();
                    temp = temp.Substring(lastDotIndex + 1).Trim();
                }
            }

            // แยกชื่อและนามสกุล ตาม วรรค
            string[] parts = temp.Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 1) _fname = parts[0];
            if (parts.Length == 2) _lname = parts[1];
        }
    }
}