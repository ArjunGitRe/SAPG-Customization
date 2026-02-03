using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model
{
    public class SmsSettings : CommerceEntity
    {
        public const string DataAreaIdColumn = "DataAreaId";
        public const string UrlColumn = "TscUrl";
        public const string VersionColumn = "TscVersion";
        public const string KeyColumn = "TscKeys";
        public const string EncryptCoulmn = "TscEncrypt";
        public const string SendColum = "TscSend";
        public const string UserIdColumn = "TscUserid";
        public const string PasswordColumn = "TscPassword";
        public const string LanguageColumn = "TscLanguage";
        public const string FlashColumn = "TscFlashSms";
        public SmsSettings() : base("TSCRETAILPARAMETERSEXT")
        {
        }
        [Key]
        [Column(DataAreaIdColumn)]
        [DataMember]
        public string DataAreaId
        {
            get
            {
                return (string)this[DataAreaIdColumn];
            }
            set
            {
                this[DataAreaIdColumn] = value;
            }
        }


        [Column(UrlColumn)]
        [DataMember]
        public string Url
        {
            get
            {
                return (string)this[UrlColumn];
            }
            set
            {
                this[UrlColumn] = value;
            }
        }

        [Column(VersionColumn)]
        [DataMember]
        public string Version
        {
            get
            {
                return (string)this[VersionColumn];
            }
            set
            {
                this[VersionColumn] = value;
            }
        }

        [Column(KeyColumn)]
        [DataMember]
        public string Key
        {
            get
            {
                return (string)this[KeyColumn];
            }
            set
            {
                this[KeyColumn] = value;
            }
        }

        [Column(EncryptCoulmn)]
        [DataMember]
        public string Encrypt
        {
            get
            {
                return (string)this[EncryptCoulmn];
            }
            set
            {
                this[EncryptCoulmn] = value;
            }
        }

       
        [Column(SendColum)]
        [DataMember]
        public string Send
        {
            get
            {
                return (string)this[SendColum];
            }
            set
            {
                this[SendColum] = value;
            }
        }


        [Column(UserIdColumn)]
        [DataMember]
        public string UserId
        {
            get
            {
                return (string)this[UserIdColumn];
            }
            set
            {
                this[UserIdColumn] = value;
            }
        }

        [Column(PasswordColumn)]
        [DataMember]
        public string Password
        {
            get
            {
                return (string)this[PasswordColumn];
            }
            set
            {
                this[PasswordColumn] = value;
            }
        }
        [Column(LanguageColumn)]
        [DataMember]
        public string Language
        {
            get
            {
                return (string)this[LanguageColumn];
            }
            set
            {
                this[LanguageColumn] = value;
            }
        }

        [Column(FlashColumn)]
        [DataMember]
        public string Flash
        {
            get
            {
                return (string)this[FlashColumn];
            }
            set
            {
                this[FlashColumn] = value;
            }
        }
    }
}





