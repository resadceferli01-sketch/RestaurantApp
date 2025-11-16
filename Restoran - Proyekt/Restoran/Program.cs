using Restoran.Models;
using System.ComponentModel;
using System.Text;
using System.Xml.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        Admin admin = new Admin() { Username = "admin", Password = "1234" };
        List<User> users = new();
        Console.WriteLine("Restoran sisteminə xoş gəlmisiniz!");
        Manager manager = new Manager();
        Manager m1 = new Manager();


        User user = new User();
        while (true)
        {
            Console.WriteLine("\n1. Admin | 2. Manager | 3. User | 0. Çıxış");
            Console.Write("Seçiminiz: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AdminMenu(admin, users);
                    break;
                case "2":
                    LoginManager(admin);
                    break;
                case "3":
                    LoginUser(admin, users);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Yanlış seçim!");
                    break;
            }
        }
    }

    static void LoginManager(Admin admin)
    {
        if (!admin.Managers.Any())
        {
            Console.WriteLine("Heç bir manager yoxdur!");
            return;
        }

        Console.Write("Manager username: ");
        string u = Console.ReadLine();
        Console.Write("Şifrə: ");
        string p = Console.ReadLine();

        var manager = admin.Managers.FirstOrDefault(m => m.Username == u && m.Password == p);
        if (manager == null)
        {
            Console.WriteLine("Yanlış məlumat!");
            return;
        }

        ManagerMenu(manager);
    }
    static void LoginUser(Admin admin, List<User> users)
    {
        Console.Write("1. Daxil ol | 2. Qeydiyyat: ");
        string c = Console.ReadLine();

        if (c == "2")
        {
            Console.Write("Yeni username: ");
            string uname = Console.ReadLine();

            if (users.Any(u => u.Username == uname))
            {
                Console.WriteLine(" Bu username artıq mövcuddur!");
                return;
            }

            Console.Write("Şifrə: ");
            string pass = Console.ReadLine();
            users.Add(new User { Username = uname, Password = pass });
            Console.WriteLine(" Qeydiyyat uğurla tamamlandı!");
        }

        Console.Write("Username: ");
        string u2 = Console.ReadLine();
        Console.Write("Şifrə: ");
        string p2 = Console.ReadLine();

        var user = users.FirstOrDefault(u => u.Username == u2 && u.Password == p2);
        if (user == null)
        {
            Console.WriteLine(" Yanlış məlumat!");
            return;
        }

        UserMenu(user, admin);
    }

    static void AdminMenu(Admin admin, List<User> users)
    {
        while (true)
        {
            Console.WriteLine("\n--- ADMIN PANEL ---");
            Console.WriteLine("1. Manager əlavə et");
            Console.WriteLine("2. Manager sil");
            Console.WriteLine("3. Managerləri göstər");
            Console.WriteLine("4. İşçi əlavə et");
            Console.WriteLine("5. İşçiləri göstər");
            Console.WriteLine("6. Balansa bax");
            Console.WriteLine("7. İstifadəçiləri göstər");
            Console.WriteLine("8. İstifadəçi sil");
            Console.WriteLine("9. Ödənişlərin siyahısına bax");
            Console.WriteLine("0. Geri dön");


            Console.Write("Seçiminiz: ");
            string ch = Console.ReadLine();
            if (ch == "0") break;

            switch (ch)
            {
                case "1":
                    Console.Write("Yeni manager username: ");
                    string muser = Console.ReadLine();
                    Console.Write("Şifrə: ");
                    string mpass = Console.ReadLine();
                    admin.AddManager(new Manager { Username = muser, Password = mpass });
                    break;

                case "2":
                    Console.Write("Silinəcək manager username: ");
                    admin.RemoveManager(Console.ReadLine());
                    break;

                case "3":
                    admin.ShowManagers();
                    break;

                case "4":
                    Console.Write("İşçi adı: ");
                    string ename = Console.ReadLine();
                    Console.Write("Vəzifə: ");
                    string pos = Console.ReadLine();
                    admin.AddEmployee(new Employee { Name = ename, Position = pos });
                    break;

                case "5":
                    admin.ShowEmployees();
                    break;

                case "6":
                    admin.ShowBalance();
                    break;

                case "7":
                    Console.WriteLine("\n--- QEYDİYYATLI USERLƏR ---");
                    if (!users.Any())
                    {
                        Console.WriteLine("Hələ heç bir user yoxdur!");
                    }
                    else
                    {
                        foreach (var u in users)
                            Console.WriteLine($"Username: {u.Username}");
                    }
                    break;

                case "8":
                    Console.Write("Silinəcək user username: ");
                    string uname = Console.ReadLine();
                    var usr = users.FirstOrDefault(u => u.Username == uname);
                    if (usr != null)
                    {
                        users.Remove(usr);
                        Console.WriteLine("İstifadəçi silindi!");
                    }
                    else
                        Console.WriteLine("Belə user tapılmadı!");
                    break;
                case "9":
                    admin.ShowPayments();
                    break;
            }
        }
    }

    static void ManagerMenu(Manager manager)
    {
        int id = 1;
        while (true)
        {
            Console.WriteLine("\n--- MANAGER PANEL ---");
            Console.WriteLine("1. Masa əlavə et");
            Console.WriteLine("2. Boş masaları göstər");
            Console.WriteLine("3. Bütün masaları göstər");
            Console.WriteLine("4. Set əlavə et");
            Console.WriteLine("5. Setlərə bax");
            Console.WriteLine("0. Geri dön");

            Console.Write("Seçiminiz: ");
            string ch = Console.ReadLine();
            if (ch == "0") break;

            switch (ch)
            {
                case "1":
                    Console.Write("Masa nömrəsi: ");
                    int num = int.Parse(Console.ReadLine());
                    Console.Write("Tutum: ");
                    int cap = int.Parse(Console.ReadLine());
                    manager.AddTable(num, cap, 0);
                    break;
                case "2":
                    manager.ShowEmptyTables();
                    break;
                case "3":
                    manager.ShowAllTables();
                    break;
                case "4":
                    Console.Write("Set adı: ");
                    string name = Console.ReadLine();
                    Console.Write("Qiymət: ");
                    decimal price = decimal.Parse(Console.ReadLine());

                    manager.AddSet(id, name, price);
                    id = id + 1;
                    //Console.WriteLine(id);
                    break;
                case "5":
                    manager.ShowAllSets();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Yanlış seçim!");
                    break;
            }
        }
    }

    static void UserMenu(User user, Admin admin)
    {
        if (!admin.Managers.Any())
        {
            Console.WriteLine("Hazırda heç bir manager və masa yoxdur.");
            return;
        }

        var manager = admin.Managers.First();
        while (true)
        {
            Console.WriteLine("\n--- USER PANEL ---");
            Console.WriteLine("1. Boş masaları göstər");
            Console.WriteLine("2. Masa rezerv et");
            Console.WriteLine("3. Istediyin seti seçin: ");
            Console.WriteLine("4. Rezerv olunmus Masani legv et: ");

            Console.WriteLine("0. Geri dön");

            Console.Write("Seçiminiz: ");
            string ch = Console.ReadLine();
            if (ch == "0") break;

            switch (ch)
            {
                case "1":
                    manager.ShowEmptyTables();
                    break;
                case "2":
                    manager.ShowEmptyTables();
                    Console.Write("Rezerv ediləcək masa nömrəsi: ");
                    int num = int.Parse(Console.ReadLine());

                    Console.WriteLine("Ödəniş növü seçin:");
                    Console.WriteLine("1. Nəğd");
                    Console.WriteLine("2. Kart");
                    PaymentType paymentType = (PaymentType)int.Parse(Console.ReadLine());

                    Console.Write("Ödəniş məbləği: ");
                    decimal pay = decimal.Parse(Console.ReadLine());

                    user.ReserveTable(manager, num, admin, pay, paymentType);
                    break;

                case "3":
                    manager.ShowAllSets();
                    Console.Write("Setin nömrəsi: ");
                    int setnum = int.Parse(Console.ReadLine());

                    Console.WriteLine("Ödəniş növü seçin:");
                    Console.WriteLine("1. Nəğd");
                    Console.WriteLine("2. Kart");
                    PaymentType setPaymentType = (PaymentType)int.Parse(Console.ReadLine());

                    string cardNum = null;

                    if (setPaymentType == PaymentType.Card)
                    {
                        Console.Write("Kart nömrəsi daxil edin (16 rəqəm): ");
                        cardNum = Console.ReadLine();

                        while (cardNum.Length != 16 || !cardNum.All(char.IsDigit))
                        {
                            Console.Write("Düzgün kart nömrəsi daxil edin (16 rəqəm): ");
                            cardNum = Console.ReadLine();
                        }
                    }

                    foreach (var set in manager.SetMenus)
                        if (setnum == set.Id)
                        {
                            admin.AddToBalance(set.Price);

                            admin.Payments.Add(new PaymentRecord
                            {
                                Username = user.Username,
                                Amount = set.Price,
                                PaymentType = setPaymentType,
                                CardNumber = cardNum,
                                Date = DateTime.Now
                            });

                            Console.WriteLine($"Set {set.Id} seçildi. Ödəniş tipi: {setPaymentType}");
                        }
                    break;


                case "4":
                    manager.ShowReservedTables();
                    Console.Write("Ləğv etmək istədiyiniz masanı daxil edin: ");
                    int num1 = int.Parse(Console.ReadLine());
                    foreach (var t in manager.Tables)
                        if (num1 == t.Number)
                            user.CancelReservation(manager, num1, admin, t.Price);
                    break;
            }
        }
    }
}





