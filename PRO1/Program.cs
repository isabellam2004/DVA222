using Gtk;
Application.Init();
Window window = new Window("GTK Test"); //Testing Gtk 3

window.SetDefaultSize(800, 600);
window.DeleteEvent += (sender, args) => Application.Quit();

window.ShowAll();

Application.Run();
