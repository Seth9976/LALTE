using System;
using System.Collections.Generic;
using System.Reflection;

namespace Rewired.Utils
{
	// Token: 0x02000460 RID: 1120
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	public static class ReflectionTools
	{
		// Token: 0x06002D05 RID: 11525 RVA: 0x0003090E File Offset: 0x0002EB0E
		public static bool IsValueType(Type type)
		{
			return type.IsValueType;
		}

		// Token: 0x06002D06 RID: 11526 RVA: 0x00030916 File Offset: 0x0002EB16
		public static bool IsEnum(Type type)
		{
			return type != null && type.IsEnum;
		}

		// Token: 0x06002D07 RID: 11527 RVA: 0x00030923 File Offset: 0x0002EB23
		public static Type GetUnderlyingEnumType(Type enumType)
		{
			if (enumType == null)
			{
				return null;
			}
			if (!ReflectionTools.IsEnum(enumType))
			{
				return null;
			}
			return Enum.GetUnderlyingType(enumType);
		}

		// Token: 0x06002D08 RID: 11528 RVA: 0x0003093A File Offset: 0x0002EB3A
		public static bool IsClass(Type type)
		{
			return type.IsClass;
		}

		// Token: 0x06002D09 RID: 11529 RVA: 0x00030942 File Offset: 0x0002EB42
		public static bool IsPrimitive(Type type)
		{
			return type.IsPrimitive;
		}

		// Token: 0x06002D0A RID: 11530 RVA: 0x0003094A File Offset: 0x0002EB4A
		public static bool IsArray(Type type)
		{
			return type.IsArray;
		}

		// Token: 0x06002D0B RID: 11531 RVA: 0x00030952 File Offset: 0x0002EB52
		public static bool DoesTypeImplement(Type type, Type baseOrInterfaceType)
		{
			return baseOrInterfaceType.IsAssignableFrom(type);
		}

		// Token: 0x06002D0C RID: 11532 RVA: 0x0003095B File Offset: 0x0002EB5B
		public static bool IsGenericType(Type type)
		{
			return type != null && type.IsGenericType;
		}

		// Token: 0x06002D0D RID: 11533 RVA: 0x00030968 File Offset: 0x0002EB68
		public static Type[] GetGenericArguments(Type type)
		{
			if (type == null)
			{
				return null;
			}
			return type.GetGenericArguments();
		}

		// Token: 0x06002D0E RID: 11534 RVA: 0x00030975 File Offset: 0x0002EB75
		public static IEnumerable<FieldInfo> GetFields(Type type)
		{
			if (type == null)
			{
				return null;
			}
			return type.GetFields();
		}

		// Token: 0x06002D0F RID: 11535 RVA: 0x00030982 File Offset: 0x0002EB82
		public static IEnumerable<FieldInfo> GetFields(Type type, ReflectionTools.BindingFlags bindingFlags)
		{
			if (type == null)
			{
				return null;
			}
			return type.GetFields(bindingFlags);
		}

		// Token: 0x06002D10 RID: 11536 RVA: 0x00030990 File Offset: 0x0002EB90
		public static IEnumerable<PropertyInfo> GetProperties(Type type)
		{
			if (type == null)
			{
				return null;
			}
			return type.GetProperties();
		}

		// Token: 0x06002D11 RID: 11537 RVA: 0x0003099D File Offset: 0x0002EB9D
		public static IEnumerable<PropertyInfo> GetProperties(Type type, ReflectionTools.BindingFlags bindingFlags)
		{
			if (type == null)
			{
				return null;
			}
			return type.GetProperties(bindingFlags);
		}

		// Token: 0x06002D12 RID: 11538 RVA: 0x000309AB File Offset: 0x0002EBAB
		public static IEnumerable<MethodInfo> GetMethods(Type type)
		{
			if (type == null)
			{
				return null;
			}
			return type.GetMethods();
		}

		// Token: 0x06002D13 RID: 11539 RVA: 0x000309B8 File Offset: 0x0002EBB8
		public static IEnumerable<MethodInfo> GetMethods(Type type, ReflectionTools.BindingFlags bindingFlags)
		{
			if (type == null)
			{
				return null;
			}
			return type.GetMethods(bindingFlags);
		}

		// Token: 0x06002D14 RID: 11540 RVA: 0x000309C6 File Offset: 0x0002EBC6
		public static bool IsDefined(Type type, Type attributeType, bool inherit)
		{
			return type != null && attributeType != null && type.IsDefined(attributeType, inherit);
		}

		// Token: 0x06002D15 RID: 11541 RVA: 0x000AD8E8 File Offset: 0x000ABAE8
		public static T GetAttribute<T>(Type type, bool inherit) where T : Attribute
		{
			T t;
			if (type == null)
			{
				t = default(T);
				return t;
			}
			try
			{
				object[] customAttributes = type.GetCustomAttributes(typeof(T), inherit);
				if (customAttributes == null || customAttributes.Length == 0)
				{
					t = default(T);
					t = t;
				}
				else
				{
					t = customAttributes[0] as T;
				}
			}
			catch
			{
				t = default(T);
			}
			return t;
		}

		// Token: 0x06002D16 RID: 11542 RVA: 0x000AD958 File Offset: 0x000ABB58
		internal static bool IsAssemblyLoaded(string assemblyName, bool useShortName, bool ignoreCase)
		{
			if (string.IsNullOrEmpty(assemblyName))
			{
				return false;
			}
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			if (assemblies == null)
			{
				return false;
			}
			for (int i = 0; i < assemblies.Length; i++)
			{
				if (ignoreCase)
				{
					if (useShortName)
					{
						if (assemblies[i].GetName().Name.Equals(assemblyName, 5))
						{
							return true;
						}
					}
					else if (assemblies[i].FullName.Equals(assemblyName, 5))
					{
						return true;
					}
				}
				else if (useShortName)
				{
					if (assemblies[i].GetName().Name.Equals(assemblyName))
					{
						return true;
					}
				}
				else if (assemblies[i].FullName.Equals(assemblyName))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002D17 RID: 11543 RVA: 0x000309D8 File Offset: 0x0002EBD8
		internal static Type GetTypeInUnityEditorAssembly(string classPath, bool ignoreCase = false)
		{
			return ReflectionTools.kWZgADBsObOYZgUTDjFhuqWtsyxqB(classPath, true, ignoreCase);
		}

		// Token: 0x06002D18 RID: 11544 RVA: 0x000309E2 File Offset: 0x0002EBE2
		internal static Type GetTypeInUnityBuildAssembly(string classPath, bool ignoreCase = false)
		{
			return ReflectionTools.kWZgADBsObOYZgUTDjFhuqWtsyxqB(classPath, false, ignoreCase);
		}

		// Token: 0x06002D19 RID: 11545 RVA: 0x000AD9EC File Offset: 0x000ABBEC
		private static Type kWZgADBsObOYZgUTDjFhuqWtsyxqB(string A_0, bool A_1, bool A_2 = false)
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				Type type = assemblies[i].GetType(A_0, false, A_2);
				if (type != null)
				{
					return type;
				}
			}
			return null;
		}

		// Token: 0x06002D1A RID: 11546 RVA: 0x000309EC File Offset: 0x0002EBEC
		internal static Type GetTypeInAssembly(string classPath, string assemblyName, bool ignoreCase = false)
		{
			return Type.GetType(classPath + ", " + assemblyName + ", Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", false, ignoreCase);
		}

		// Token: 0x06002D1B RID: 11547 RVA: 0x000ADA24 File Offset: 0x000ABC24
		public static TRet GetPrivateField<T, TRet>(T obj, string name)
		{
			ReflectionTools.BindingFlags bindingFlags = ReflectionTools.BindingFlags.Instance | ReflectionTools.BindingFlags.NonPublic;
			return (TRet)((object)typeof(T).GetField(name, bindingFlags).GetValue(obj));
		}

		// Token: 0x06002D1C RID: 11548 RVA: 0x000ADA58 File Offset: 0x000ABC58
		public static TRet GetPrivateProperty<T, TRet>(T obj, string name)
		{
			ReflectionTools.BindingFlags bindingFlags = ReflectionTools.BindingFlags.Instance | ReflectionTools.BindingFlags.NonPublic;
			return (TRet)((object)typeof(T).GetProperty(name, bindingFlags).GetValue(obj, null));
		}

		// Token: 0x06002D1D RID: 11549 RVA: 0x000ADA8C File Offset: 0x000ABC8C
		public static void SetPrivateField<T>(T obj, string name, object value)
		{
			ReflectionTools.BindingFlags bindingFlags = ReflectionTools.BindingFlags.Instance | ReflectionTools.BindingFlags.NonPublic;
			typeof(T).GetField(name, bindingFlags).SetValue(obj, value);
		}

		// Token: 0x06002D1E RID: 11550 RVA: 0x000ADABC File Offset: 0x000ABCBC
		public static void SetPrivateProperty<T>(T obj, string name, object value)
		{
			ReflectionTools.BindingFlags bindingFlags = ReflectionTools.BindingFlags.Instance | ReflectionTools.BindingFlags.NonPublic;
			typeof(T).GetProperty(name, bindingFlags).SetValue(obj, value, null);
		}

		// Token: 0x06002D1F RID: 11551 RVA: 0x000ADAEC File Offset: 0x000ABCEC
		public static TRet CallPrivateMethod<T, TRet>(T obj, string name, params object[] param)
		{
			ReflectionTools.BindingFlags bindingFlags = ReflectionTools.BindingFlags.Instance | ReflectionTools.BindingFlags.NonPublic;
			return (TRet)((object)typeof(T).GetMethod(name, bindingFlags).Invoke(obj, param));
		}

		// Token: 0x06002D20 RID: 11552 RVA: 0x00030A06 File Offset: 0x0002EC06
		public static MethodInfo GetMethodInfo(Delegate @delegate)
		{
			if (@delegate == null)
			{
				return null;
			}
			return @delegate.Method;
		}

		// Token: 0x02000461 RID: 1121
		[Flags]
		public enum BindingFlags
		{
			// Token: 0x04001A9F RID: 6815
			IgnoreCase = 1,
			// Token: 0x04001AA0 RID: 6816
			DeclaredOnly = 2,
			// Token: 0x04001AA1 RID: 6817
			Instance = 4,
			// Token: 0x04001AA2 RID: 6818
			Static = 8,
			// Token: 0x04001AA3 RID: 6819
			Public = 16,
			// Token: 0x04001AA4 RID: 6820
			NonPublic = 32,
			// Token: 0x04001AA5 RID: 6821
			FlattenHierarchy = 64
		}
	}
}
