using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGSG.Web.Models.Utilerias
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

        private ushort ows_IDField;

        private ulong ows_TitleField;

        private string ows_CUENTAField;

        private string ows_PERTENECEAField;

        private string ows_AdministracionField;

        private string ows_TIPOSERVICIOField;

        private string ows_CAPACIDADINFINITUMField;

        private string ows_Nombre1Field;

        private string ows_DIRE1Field;

        private string ows_COLONIAField;

        private ushort ows_CPField;

        private string ows_CLSCIUDADField;

        private string ows_CLSCIUD2Field;

        private string ows_FECHAALTAField;

        private string ows_ESTATUSField;

        private string ows_USUARIOQUETIENE_x0Field;

        private string ows_PUESTOField;

        private string ows_AREAField;

        private string ows_JUSTIFICACIONDELUSField;

        private string ows_CONFIRMACIONDEESTAField;

        private string ows_ModifiedField;

        private string ows_EditorField;

        private string ows_ExpedienteField;

        private byte ows__ModerationStatusField;

        private byte ows__LevelField;

        private string ows_UniqueIdField;

        private string ows_FSObjTypeField;

        private string ows_MetaInfoField;

        private byte ows_owshiddenversionField;

        private string ows_CreatedField;

        private string ows_PermMaskField;

        private string ows_FileRefField;

        private string ows_NombredelInmuebleField;

        private string ows_RedField;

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
        public ulong ows_Title
        {
            get
            {
                return this.ows_TitleField;
            }
            set
            {
                this.ows_TitleField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_CUENTA
        {
            get
            {
                return this.ows_CUENTAField;
            }
            set
            {
                this.ows_CUENTAField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute("ows_PERTENECE A")]
        public string ows_PERTENECEA
        {
            get
            {
                return this.ows_PERTENECEAField;
            }
            set
            {
                this.ows_PERTENECEAField = value;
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
        [System.Xml.Serialization.XmlAttributeAttribute("ows_TIPO SERVICIO")]
        public string ows_TIPOSERVICIO
        {
            get
            {
                return this.ows_TIPOSERVICIOField;
            }
            set
            {
                this.ows_TIPOSERVICIOField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute("ows_CAPACIDAD INFINITUM")]
        public string ows_CAPACIDADINFINITUM
        {
            get
            {
                return this.ows_CAPACIDADINFINITUMField;
            }
            set
            {
                this.ows_CAPACIDADINFINITUMField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_Nombre1
        {
            get
            {
                return this.ows_Nombre1Field;
            }
            set
            {
                this.ows_Nombre1Field = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_DIRE1
        {
            get
            {
                return this.ows_DIRE1Field;
            }
            set
            {
                this.ows_DIRE1Field = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_COLONIA
        {
            get
            {
                return this.ows_COLONIAField;
            }
            set
            {
                this.ows_COLONIAField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ushort ows_CP
        {
            get
            {
                return this.ows_CPField;
            }
            set
            {
                this.ows_CPField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_CLSCIUDAD
        {
            get
            {
                return this.ows_CLSCIUDADField;
            }
            set
            {
                this.ows_CLSCIUDADField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_CLSCIUD2
        {
            get
            {
                return this.ows_CLSCIUD2Field;
            }
            set
            {
                this.ows_CLSCIUD2Field = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute("ows_FECHA ALTA")]
        public string ows_FECHAALTA
        {
            get
            {
                return this.ows_FECHAALTAField;
            }
            set
            {
                this.ows_FECHAALTAField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_ESTATUS
        {
            get
            {
                return this.ows_ESTATUSField;
            }
            set
            {
                this.ows_ESTATUSField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute("ows_USUARIO QUE TIENE_x0")]
        public string ows_USUARIOQUETIENE_x0
        {
            get
            {
                return this.ows_USUARIOQUETIENE_x0Field;
            }
            set
            {
                this.ows_USUARIOQUETIENE_x0Field = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_PUESTO
        {
            get
            {
                return this.ows_PUESTOField;
            }
            set
            {
                this.ows_PUESTOField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_AREA
        {
            get
            {
                return this.ows_AREAField;
            }
            set
            {
                this.ows_AREAField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute("ows_JUSTIFICACION DEL US")]
        public string ows_JUSTIFICACIONDELUS
        {
            get
            {
                return this.ows_JUSTIFICACIONDELUSField;
            }
            set
            {
                this.ows_JUSTIFICACIONDELUSField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute("ows_CONFIRMACION DE ESTA")]
        public string ows_CONFIRMACIONDEESTA
        {
            get
            {
                return this.ows_CONFIRMACIONDEESTAField;
            }
            set
            {
                this.ows_CONFIRMACIONDEESTAField = value;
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
        public string ows_Expediente
        {
            get
            {
                return this.ows_ExpedienteField;
            }
            set
            {
                this.ows_ExpedienteField = value;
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
        [System.Xml.Serialization.XmlAttributeAttribute("ows_Nombre del Inmueble")]
        public string ows_NombredelInmueble
        {
            get
            {
                return this.ows_NombredelInmuebleField;
            }
            set
            {
                this.ows_NombredelInmuebleField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ows_Red
        {
            get
            {
                return this.ows_RedField;
            }
            set
            {
                this.ows_RedField = value;
            }
        }
    }





}
