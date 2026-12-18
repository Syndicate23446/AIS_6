using Model;
using Model.Banks;
using Shared.Interfaces;
using System;
using View;
using System.Windows.Forms;

namespace Presenter
{
    /// <summary>
    /// Точка входа в приложение.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            IBankService[] banks = { new Sberbank(), new Gazprombank() };

            EmployeeFactory factory = new EmployeeFactory();

            IEmployeeLogic logic = new EmployeeLogic(factory, banks);

            RunWinForms(logic);
        }

        private static void RunWinForms(IEmployeeLogic logic)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (MainForm mainForm = new MainForm())
            {
                using (Presenter presenter = new Presenter(mainForm, logic))
                {
                    presenter.Initialize();

                    Application.Run(mainForm);
                }
            }
        }
    }
}
