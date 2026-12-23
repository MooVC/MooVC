namespace MooVC.Syntax.Resource
{
    public partial class Item
    {
        /// <summary>
        /// Represents a resource file attribute scope.
        /// </summary>
        public enum Scope
        {
            /// <summary>
            /// Generates a strongly typed resource class accessible within the assembly.
            /// </summary>
            Internal,

            /// <summary>
            /// Generates a strongly typed resource class accessible from other assemblies.
            /// </summary>
            Public,
        }
    }
}