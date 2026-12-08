using Webshop.Utils;

namespace Webshop.Menus
{
    internal abstract class BaseMenu
    {
        private readonly List<(string Label, Action action)> _options = new();

        protected void AddOption(string label, Action action) => _options.Add((label, action));
      
        public void Run(string exit_message, string menuName)
        {
            while(true)
            {
                Console.WriteLine(menuName);
                Console.WriteLine();

                for ( int i =0; i < _options.Count; i++ )
                {
                    Console.WriteLine($"{i+1} - {_options[i].Label}");

                }

                var chosen = InputReader.ReadInt($"Choose option (1-{_options.Count}): ", 1, _options.Count);

                if( chosen == _options.Count )
                {
                    Console.WriteLine($"{exit_message}\n\n");
                    return;
                }

                _options[chosen - 1].action();
            }
        }
    }
}
