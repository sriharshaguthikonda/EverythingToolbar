using System;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using EverythingToolbar.Platform.Shell;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    public sealed class ShellFileOperationInteropTests
    {
        private static readonly (string Name, int ParameterCount)[] ExpectedMethods =
        {
            ("Advise", 2),
            ("Unadvise", 1),
            ("SetOperationFlags", 1),
            ("SetProgressMessage", 1),
            ("SetProgressDialog", 1),
            ("SetProperties", 1),
            ("SetOwnerWindow", 1),
            ("ApplyPropertiesToItem", 1),
            ("ApplyPropertiesToItems", 1),
            ("RenameItem", 3),
            ("RenameItems", 2),
            ("MoveItem", 4),
            ("MoveItems", 2),
            ("CopyItem", 4),
            ("CopyItems", 2),
            ("DeleteItem", 2),
            ("DeleteItems", 1),
            ("NewItem", 5),
            ("PerformOperations", 0),
            ("GetAnyOperationsAborted", 1),
        };

        [Fact]
        public void IFileOperationMethodMetadataOrderMatchesWindowsSdkVtable()
        {
            var methods = GetFileOperationMethods();

            Assert.Equal(
                ExpectedMethods.Select(expected => expected.Name).ToArray(),
                methods.Select(method => method.Name).ToArray()
            );
        }

        [Fact]
        public void IFileOperationParameterCountsMatchWindowsSdkAbi()
        {
            var methods = GetFileOperationMethods();

            Assert.Equal(
                ExpectedMethods.Select(expected => expected.ParameterCount).ToArray(),
                methods.Select(method => method.GetParameters().Length).ToArray()
            );
        }

        [Fact]
        public void IFileOperationComIdentityAndPreserveSigMatchWindowsSdkAbi()
        {
            var interfaceType = GetFileOperationInterface();
            Assert.True(interfaceType.IsImport, "IFileOperation must remain a COM-imported interface.");

            var guid = interfaceType.GetCustomAttribute<GuidAttribute>();
            Assert.NotNull(guid);
            Assert.Equal("947AAB5F-0A5C-4C13-B4D6-4BF7836FC9F8", guid!.Value);

            var interfaceTypeAttribute = interfaceType.GetCustomAttribute<InterfaceTypeAttribute>();
            Assert.NotNull(interfaceTypeAttribute);
            Assert.Equal(ComInterfaceType.InterfaceIsIUnknown, interfaceTypeAttribute!.Value);

            Assert.All(
                GetFileOperationMethods(),
                method =>
                    Assert.True(
                        (method.GetMethodImplementationFlags() & MethodImplAttributes.PreserveSig) != 0,
                        $"{method.Name} must preserve its HRESULT signature."
                    )
            );
        }

        private static Type GetFileOperationInterface() =>
            typeof(FileOperationsService).GetNestedType("IFileOperation", BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("FileOperationsService.IFileOperation was not found.");

        private static MethodInfo[] GetFileOperationMethods() =>
            GetFileOperationInterface()
                .GetMethods(
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly
                )
                .OrderBy(method => method.MetadataToken)
                .ToArray();
    }
}
