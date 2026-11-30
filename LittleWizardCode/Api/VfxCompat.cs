using System.Reflection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace LittleWizard.LittleWizardCode.Api;

// 0.114 给这两个方法尾部补了 bool forceIfDead = false，0.111 的旧签名因此消失。
// 反射按“前两个参数一致 + 其余必须带默认值”取当前版本的方法，并自动补齐默认值。
public static class VfxCompat
{
    private static readonly Lazy<MethodInfo?> PlayOnCreatureCenterMethod = new(() =>
        FindStaticWithOptionalTail(
            typeof(VfxCmd),
            nameof(VfxCmd.PlayOnCreatureCenter),
            typeof(Creature),
            typeof(string)
        )
    );

    private static readonly Lazy<MethodInfo?> PlayOnCreatureMethod = new(() =>
        FindStaticWithOptionalTail(
            typeof(VfxCmd),
            nameof(VfxCmd.PlayOnCreature),
            typeof(Creature),
            typeof(string)
        )
    );

    public static void PlayOnCreatureCenter(Creature target, string path) =>
        Invoke(PlayOnCreatureCenterMethod, nameof(VfxCmd.PlayOnCreatureCenter), target, path);

    public static void PlayOnCreature(Creature target, string path) =>
        Invoke(PlayOnCreatureMethod, nameof(VfxCmd.PlayOnCreature), target, path);

    private static void Invoke(Lazy<MethodInfo?> method, string name, Creature target, string path)
    {
        var resolved =
            method.Value
            ?? throw new MissingMethodException($"VfxCmd.{name} not found on this game version.");
        resolved.Invoke(null, BindArguments(resolved, target, path));
    }

    private static MethodInfo? FindStaticWithOptionalTail(
        Type type,
        string name,
        params Type[] leadingTypes
    ) =>
        type.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(m => m.Name == name)
            .Where(m =>
                m.GetParameters() is { } parameters
                && parameters.Length >= leadingTypes.Length
                && parameters
                    .Take(leadingTypes.Length)
                    .Select(p => p.ParameterType)
                    .SequenceEqual(leadingTypes)
                && parameters.Skip(leadingTypes.Length).All(p => p.IsOptional || p.HasDefaultValue)
            )
            .OrderBy(m => m.GetParameters().Length)
            .FirstOrDefault();

    // 反射不会套用 C# 的可选默认值，这里按方法自身声明的默认值补齐
    private static object?[] BindArguments(MethodBase method, params object?[] supplied)
    {
        var parameters = method.GetParameters();
        var arguments = new object?[parameters.Length];
        for (var i = 0; i < parameters.Length; i++)
        {
            arguments[i] =
                i < supplied.Length ? supplied[i]
                : parameters[i].HasDefaultValue ? parameters[i].DefaultValue
                : Type.Missing;
        }
        return arguments;
    }
}
