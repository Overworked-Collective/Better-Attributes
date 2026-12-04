using System.Collections.Generic;
using System.Reflection;
using Tooling.Reflection;

namespace BetterAttributes
{
    public static class BetterAttributeUtility
    {
        public static void DrawButtons(object target)
        {
            IEnumerable<MethodInfo> buttons = ReflectionUtility.GetAllMethods(target, m => m.GetCustomAttributes(typeof(ButtonAttribute), true).Length > 0);
            foreach (var button in buttons)
            {
                DrawButton(target, button);
            }
        }

        private static void DrawButton(object target, MethodInfo method)
        {
            ButtonAttributeDrawer.DrawButton(target, method);
        }
    }
}
