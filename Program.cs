using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.Win32;
using MyFirstClassLibrary;

namespace Practice_OOP_Csharp
{
    internal class Program
    {
        public abstract class clsPerson
        {
            public int ID;
            public string FirstName;
            public string LastName;
            public string Phone;
            public string Email;

            public string FullName()
            {
                return FirstName + " " + LastName;
            }
            public clsPerson(int ID,string FirstName,string LastName,string Phone,string Email)
            {
                this.ID = ID;
                this.FirstName = FirstName;
                this.LastName = LastName;
                this.Phone = Phone;
                this.Email = Email;

            }
            public abstract void ShowInfos();
            
        }
        class clsEmployee : clsPerson
        {
            public int Salary;
            public string Department;

            public clsEmployee(int ID,string FirstName,string LastName,string Phone,
                string Email,int Salary,string Department) :
                base(ID,FirstName,LastName,Phone,Email)
            {
                this.Salary = Salary;
                this.Department = Department;
            }
            public override void ShowInfos()
            {
                Console.WriteLine("Employee Informations :");
                Console.WriteLine("ID = " + ID);
                Console.WriteLine("FirstName = " + FirstName);
                Console.WriteLine("LastName = " + LastName);
                Console.WriteLine("Phone = " + Phone);
                Console.WriteLine("Email = " + Email);
                Console.WriteLine("Department = " + Department);
                Console.WriteLine("Salary = " + Salary);
            }

        }

        class clsClass1
        {
            public virtual void HeyFromBaseClass()
            {
                Console.WriteLine("Hey From Base Class");
            }
            public virtual void HeyFromBaseClass1()
            {
                Console.WriteLine("Hey From Base Class (1)");
            }
        }
        class clsClass2 : clsClass1
        {
            public override void HeyFromBaseClass()
            {
                Console.WriteLine("Hey From Derived Class");
            }
            public new void HeyFromBaseClass1()
            {
                Console.WriteLine("Hey From Derived Class (1)");
            }
        }

        public interface IPerson
        {
            int ID { get; set; }
            string Name { get; set; }
            string Phone { get; set; }
            string Email { get; set; }

            void ShowInfos();
            void HelloInterface();
            void SendEmail(string message);
            void SendPhone(string message);

        }

        public class clsPerson101 : IPerson
        {
            
            public int ID
            {
                get;
                set;
            }
            public string Name { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }

            public void ShowInfos()
            {
                Console.WriteLine("Employee Informations :");
                Console.WriteLine("ID = " + ID);
                Console.WriteLine("Name = " + Name);
                Console.WriteLine("Phone = " + Phone);
                Console.WriteLine("Email = " + Email);
                
            }
            public void HelloInterface()
            {
                Console.WriteLine("Hello Interface");

            }
            public void SendEmail(String message)
            {
                Console.WriteLine("Email Message = " + message);
            }
            public void SendPhone(String message)
            {
                Console.WriteLine("Phone Message = " + message);
            }

        }

        public partial class clsCar
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Model { get; set; }
            public int Price { get; set; }

            public clsCar(int ID,string Name,string Model,int Price)
            {
                this.ID = ID;
                this.Name = Name;
                this.Model = Model;
                this.Price = Price;
            }
            partial void ThisISPartialFonction();

            

        }
        public partial class clsCar
        {
            public void ShowCarInfos()
            {
                Console.WriteLine("Car ID = " + ID);
                Console.WriteLine("Car Name = " + Name);
                Console.WriteLine("Car Model = " + Model);
                Console.WriteLine("Car Price = " + Price);
            }
            partial void ThisISPartialFonction()
            {
                Console.WriteLine("Hey This is The Part one of Partial Fonction");
            }
            public void CallThePartialFonction()
            {
                ThisISPartialFonction();
            }

        }

        // Practice invoice Problem : 

        class clsItem
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public int UnitPrice { get; set; }
            public int Quantity { get; set; }
            public int TotalPrice => UnitPrice * Quantity;

            public clsItem(int ID,string Name,int UnitPrice,int Quantity)
            {
                this.ID = ID;
                this.Name = Name;
                this.UnitPrice = UnitPrice;
                this.Quantity = Quantity;
            }
        }

        class clsInvoice
        {
            public int ID { get; set; }
            DateTime InvoiceDate { get; set; }

            List <clsItem> Items = new List <clsItem> ();

            public clsInvoice()
            {
                ID = 1; // For exemple
                InvoiceDate = DateTime.Now; // For exemple 
                Items = null; // For exemple 
                // But in the real world , It's totly defferent .
            }

            public void AddItem()
            {
                Console.WriteLine("Hey ,Please Enter Item Infos : ");
                Console.WriteLine("Name = ");
                string ItemName = Console.ReadLine ();
                Console.WriteLine("UnitPrice = ");
                string UnitPrice = Console.ReadLine ();
                Console.WriteLine("Quantity = ");
                string Quantity = Console.ReadLine ();
                Console.WriteLine("=======================================");

                Items.Add(
                    new clsItem((Items.Count + 1), ItemName, int.Parse(UnitPrice), int.Parse(Quantity))
                    );
            }
            public void PrintItems()
            {
                if (Items.Count == 0) Console.WriteLine("Empty Invoice :-(");
                else
                {
                    foreach(clsItem item in Items)
                    {
                        Console.WriteLine(item.Name + " " + item.UnitPrice.ToString() + " DH " + " * "
                            + item.Quantity.ToString() );
                    }
                }
            }
            public void PrintInvoiceInfos()
            {
                Console.WriteLine("=================== Invoice Info ====================");
                Console.WriteLine("Invoice ID = " + ID);
                Console.WriteLine("Invoice Time = " + InvoiceDate);
                Console.WriteLine("----- Items -----");
                PrintItems();
                Console.WriteLine("-----------------");
                Console.WriteLine("======================================================");
                
            }

        }






        static void Main(string[] args)
        {

            clsInvoice MyInvoice = new clsInvoice();
            bool ItemMore = true;
            
            while(ItemMore)
            {
                MyInvoice.AddItem();

                Console.WriteLine("You Want To Add More Items ? (Y or N) : ");
                string Answr = Console.ReadLine ();
                if(Answr.ToUpper() == "Y")
                {
                    ItemMore = false;
                }
            }
            MyInvoice.PrintInvoiceInfos();

            Console.ReadKey();
        }
    }
}
