using System;
using ConsoleApp2.Core.Logic;
using ConsoleApp2.UI;

public class Start
{
    private readonly Login _login;
    private readonly RegistrationUI _registerUI;
    private readonly LoginUI _loginUI;
    private readonly MenuUI _menuUI;
    private readonly ReservationUI _reservationUI;
    private readonly OrderUI _orderUI;
    private readonly BillManagerUI _billManagerUI;
    private readonly BillPaymentUI _billPaymentUI;

    public Start()
    {
        _login = Login.Instance;
        _registerUI = new RegistrationUI(this);
        _loginUI = new LoginUI(this);
        _menuUI = new MenuUI(this);
        _reservationUI = new ReservationUI(this);
        _orderUI = new OrderUI(this);
        _billManagerUI = new BillManagerUI(this);
        _billPaymentUI = new BillPaymentUI(this);     
    }

    public void Welcome()
    {
        Console.WriteLine("Welkom bij de applicatie. \nToets een key om verder te gaan.");
        Console.ReadKey();
        Dashboard();
    }

    public void Dashboard()
    {
        Console.Clear();
        Console.WriteLine($"Welkom");
        Console.WriteLine("Kies uit een van de volgende opties:\n\n[1] Registreren \n[2] Inloggen \n[3] Bekijk menu");
      
        ConsoleKeyInfo userInput = Console.ReadKey();
        Console.Clear();

        switch (userInput.Key)
        {
            case ConsoleKey.D1:
                _registerUI.RegisterFlow();
                break;
            case ConsoleKey.D2:
                _loginUI.LoginFlow();                     
                break;
            case ConsoleKey.D3:
                _menuUI.MenuFlow();                         
                break;
            default:
                Dashboard();
                break;
        }
    }

    public void UserDashboard(string userName)
    {
        Console.Clear();
        Console.WriteLine($"Welkom {userName}");
        Console.WriteLine("Kies uit een van de volgende opties:\n\n[1] Bekijk menu \n[2] Tafel reserveren \n[3] Bestellen \n[4] Bestellingen beheren \n[5] Bekijk rekening");
       
        ConsoleKeyInfo userInput = Console.ReadKey();
        Console.Clear();

        switch (userInput.Key)
        {
            case ConsoleKey.D1:
                _menuUI.MenuFlow();
                break;
            case ConsoleKey.D2:
                _reservationUI.ReservationFlow();
                break;
            case ConsoleKey.D3:
                _orderUI.OrderFlow();
                break;
            case ConsoleKey.D4:
                _billManagerUI.BillManagerFlow();
                break;
            case ConsoleKey.D5:
                _billPaymentUI.BillPaymentFlow();              
                break;
            default:
                UserDashboard(userName);
                break;
        }
    }

}