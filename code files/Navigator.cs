namespace SkiResort;

public static class Navigator
{
    private static readonly ApplicationContext Context = new ApplicationContext();

    public static void Run(Form first)
    {
        Context.MainForm = first;
        Application.Run(Context);
    }

    public static void GoTo(Form next)
    {
        Form old = Context.MainForm;
        Context.MainForm = next;

        next.Opacity = 0;
        next.Show();
        next.Update();
        next.Opacity = 1;

        old?.Close();
    }
}
