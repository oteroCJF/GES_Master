namespace DGSG.Web.Models
{
    // NOTA: El código generado puede requerir, como mínimo, .NET Framework 4.5 o .NET Core/Standard 2.0.
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:schemas-microsoft-com:rowset")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:schemas-microsoft-com:rowset", IsNullable = false)]
    public partial class data
    {

        private row[] rowField;

        private ushort itemCountField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("row", Namespace = "#RowsetSchema")]
        public row[] row
        {
            get
            {
                return this.rowField;
            }
            set
            {
                this.rowField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ushort ItemCount
        {
            get
            {
                return this.itemCountField;
            }
            set
            {
                this.itemCountField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "#RowsetSchema")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "#RowsetSchema", IsNullable = false)]
    public partial class row
    {

        private ushort ows_campo1Field;

        private string ows_campo3Field;

        private string ows_campo4Field;

        private string ows_AdministracionField;

        private string ows_InmuebleField;

        private string ows_FechaEnvioField;

        private string ows_NumeroFacturaField;

        private string ows_FacturaField;

        private string ows_NumeroNotaCreditoField;

        private string ows_NotaCreditoField;

        private string ows_ValidacionSatField;

        private string ows_FechaValidacionField;

        private string ows_ModifiedField;

        private string ows_EditorField;

        private byte ows__ModerationStatusField;

        private byte ows__LevelField;

        private string ows_UniqueIdField;

        private string ows_FSObjTypeField;

        private string ows_FileRefField;

        private string ows_MetaInfoField;

        private ushort ows_IDField;

        private byte ows_owshiddenversionField;

        private string ows_CreatedField;

        private string ows_PermMaskField;

        private string ows_EstatusDGField;

        private string ows_campo11Field;

        private string ows_campo12Field;

        private string ows_campo13Field;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ushort ows_campo1
        {
            get
            {
                return this.ows_campo1Field;
            }
            set
            {
                this.ows_campo1Field = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_campo3
        {
            get
            {
                return this.ows_campo3Field;
            }
            set
            {
                this.ows_campo3Field = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_campo4
        {
            get
            {
                return this.ows_campo4Field;
            }
            set
            {
                this.ows_campo4Field = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_Administracion
        {
            get
            {
                return this.ows_AdministracionField;
            }
            set
            {
                this.ows_AdministracionField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_Inmueble
        {
            get
            {
                return this.ows_InmuebleField;
            }
            set
            {
                this.ows_InmuebleField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_FechaEnvio
        {
            get
            {
                return this.ows_FechaEnvioField;
            }
            set
            {
                this.ows_FechaEnvioField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_NumeroFactura
        {
            get
            {
                return this.ows_NumeroFacturaField;
            }
            set
            {
                this.ows_NumeroFacturaField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_Factura
        {
            get
            {
                return this.ows_FacturaField;
            }
            set
            {
                this.ows_FacturaField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_NumeroNotaCredito
        {
            get
            {
                return this.ows_NumeroNotaCreditoField;
            }
            set
            {
                this.ows_NumeroNotaCreditoField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_NotaCredito
        {
            get
            {
                return this.ows_NotaCreditoField;
            }
            set
            {
                this.ows_NotaCreditoField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_ValidacionSat
        {
            get
            {
                return this.ows_ValidacionSatField;
            }
            set
            {
                this.ows_ValidacionSatField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_FechaValidacion
        {
            get
            {
                return this.ows_FechaValidacionField;
            }
            set
            {
                this.ows_FechaValidacionField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_Modified
        {
            get
            {
                return this.ows_ModifiedField;
            }
            set
            {
                this.ows_ModifiedField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_Editor
        {
            get
            {
                return this.ows_EditorField;
            }
            set
            {
                this.ows_EditorField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public byte ows__ModerationStatus
        {
            get
            {
                return this.ows__ModerationStatusField;
            }
            set
            {
                this.ows__ModerationStatusField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public byte ows__Level
        {
            get
            {
                return this.ows__LevelField;
            }
            set
            {
                this.ows__LevelField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_UniqueId
        {
            get
            {
                return this.ows_UniqueIdField;
            }
            set
            {
                this.ows_UniqueIdField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_FSObjType
        {
            get
            {
                return this.ows_FSObjTypeField;
            }
            set
            {
                this.ows_FSObjTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_FileRef
        {
            get
            {
                return this.ows_FileRefField;
            }
            set
            {
                this.ows_FileRefField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_MetaInfo
        {
            get
            {
                return this.ows_MetaInfoField;
            }
            set
            {
                this.ows_MetaInfoField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ushort ows_ID
        {
            get
            {
                return this.ows_IDField;
            }
            set
            {
                this.ows_IDField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public byte ows_owshiddenversion
        {
            get
            {
                return this.ows_owshiddenversionField;
            }
            set
            {
                this.ows_owshiddenversionField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_Created
        {
            get
            {
                return this.ows_CreatedField;
            }
            set
            {
                this.ows_CreatedField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_PermMask
        {
            get
            {
                return this.ows_PermMaskField;
            }
            set
            {
                this.ows_PermMaskField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_EstatusDG
        {
            get
            {
                return this.ows_EstatusDGField;
            }
            set
            {
                this.ows_EstatusDGField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_campo11
        {
            get
            {
                return this.ows_campo11Field;
            }
            set
            {
                this.ows_campo11Field = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_campo12
        {
            get
            {
                return this.ows_campo12Field;
            }
            set
            {
                this.ows_campo12Field = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_campo13
        {
            get
            {
                return this.ows_campo13Field;
            }
            set
            {
                this.ows_campo13Field = value;
            }
        }
    }
}
