using Microsoft.Maui.Controls;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace HabitTracker.MAUI.Platforms.Android
{
    public static class RippleEffect
    {
        public static void Apply(View view)
        {
            view.HandlerChanged += (s, e) =>
            {
                if (view.Handler is ViewHandler handler)
                {
                    var nativeView = handler.PlatformView;
                    if (nativeView == null)
                        return;

                    // ✅ Force Android SDK namespace
                    using var outValue = new global::Android.Util.TypedValue();
                    var context = nativeView.Context;

                    context.Theme.ResolveAttribute(
                        global::Android.Resource.Attribute.SelectableItemBackground,
                        outValue,
                        true);

                    nativeView.Foreground =
                        context.GetDrawable(outValue.ResourceId);

                    nativeView.Clickable = true;
                    nativeView.Focusable = true;
                }
            };
        }
    }
}
