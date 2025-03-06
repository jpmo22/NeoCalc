using OutSystems.ExternalLibraries.SDK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeoCalc.Structures
{
    [OSStructure(Description = "The parameter object.")]
    /// <summary>
    /// The parameter object.
    /// </summary>
    public struct Parameter
    {
        [OSStructureField(DataType = OSDataType.Text, Description = "Name of the parameter.")]
        /// <summary>
        /// Name of the parameter.
        /// </summary>
        public required string Name { get; set; }

        [OSStructureField(DataType = OSDataType.Text, Description = "Type of the parameter.\nAvailable types: TEXT, INTEGER, DECIMAL, BOOLEAN, DATETIME")]
        /// <summary>
        /// The type of the parameter.
        /// Available types: TEXT, INTEGER, DECIMAL, BOOLEAN, DATETIME
        /// </summary>
        public required string Type { get; set; }

        [OSStructureField(DataType = OSDataType.Text, Description = "Text value of the paramter.")]
        /// <summary>
        /// Text value of the paramter.
        /// </summary>
        public string TextValue { get; set; }

        [OSStructureField(DataType = OSDataType.LongInteger, Description = "LongInteger value of the paramter.")]
        /// <summary>
        /// LongInteger value of the paramter.
        /// </summary>
        public long LongIntegerValue { get; set; }

        [OSStructureField(DataType = OSDataType.Decimal, Description = "Double value of the paramter.")]
        /// <summary>
        /// Double value of the paramter.
        /// </summary>
        public double DoubleValue { get; set; }

        [OSStructureField(DataType = OSDataType.Boolean, Description = "Boolean value of the paramter.")]
        /// <summary>
        /// Boolean value of the paramter.
        /// </summary>
        public bool BooleanValue { get; set; }

        [OSStructureField(DataType = OSDataType.DateTime, Description = "DateTime value of the paramter.")]
        /// <summary>
        /// DateTime value of the paramter.
        /// </summary>
        public DateTime DateTimeValue { get; set; }
    }
}
