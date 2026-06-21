namespace MvpPatternDemo;

public class UserModel
{
    public string Name { get; set; }
}

public interface IUserView
{
    string UserName { get; set; }

    void ShowMessage(string message);
}

public class ConsoleUserView : IUserView
{
    public string UserName { get; set; }

    public void ShowMessage(string message)
    {
        Console.WriteLine(message);
    }
}

public class UserPresenter
{
    private readonly IUserView view;
    private readonly UserModel model;

    public UserPresenter(IUserView view, UserModel model)
    {
        this.view = view;
        this.model = model;
    }

    public void SaveUser()
    {
        model.Name = view.UserName;
        view.ShowMessage($"User '{model.Name}' saved successfully.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        UserModel model = new UserModel();
        ConsoleUserView view = new ConsoleUserView();

        Console.Write("Enter user name: ");
        view.UserName = Console.ReadLine();

        UserPresenter presenter = new UserPresenter(view, model);
        presenter.SaveUser();

        Console.ReadKey();
    }
}