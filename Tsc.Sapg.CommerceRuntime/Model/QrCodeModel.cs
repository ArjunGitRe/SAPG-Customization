using Microsoft.Dynamics.Commerce.Runtime.ComponentModel.DataAnnotations;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model
{
    public class QrCodeModel: CommerceEntity
    {
        public const string TransactionIdColumn = "TRANSACTIONID";
        public const string StoreNumberColumn = "STORE";
        public const string TerminalColumn = "TERMINAL";
        public const string DataAreaIdColumn = "DATAAREAID";
        public const string QrCodeColumn = "QRCODE";
        public const string ReceiptIdColumn = "RECEIPTID";
        public const string TransDateColumn = "TRANSDATE";
        public const string StatusColumn = "STATUS";
        public const string ErrorColumn = "ERRORMESSAGE";
        public const string ReplicationCounterColumn = "REPLICATIONCOUNTERFROMORGIN";

        public QrCodeModel():base("QrCodeModel")
        {

        }
        [System.ComponentModel.DataAnnotations.Key]
        [DataMember]
        [Column(ReplicationCounterColumn)]
        public string ReplicationCounterFromOrgin
        {
            get { return (string)this[ReplicationCounterColumn]; }
            set { this[ReplicationCounterColumn] = value; }
        }

        [DataMember]
        [Column(TransactionIdColumn)]
        public string TransactionId
        {
            get { return (string)this[TransactionIdColumn]; }
            set { this[TransactionIdColumn] = value; }
        }

        [DataMember]
        [Column(StoreNumberColumn)]
        public string Store
        {
            get { return (string)this[StoreNumberColumn]; }
            set { this[StoreNumberColumn] = value; }
        }

        [DataMember]
        [Column(TerminalColumn)]
        public string Terminal
        {
            get { return (string)this[TerminalColumn]; }
            set { this[TerminalColumn] = value; }
        }

        [DataMember]
        [Column(DataAreaIdColumn)]
        public string DATAAREAID
        {
            get { return (string)this[DataAreaIdColumn]; }
            set { this[DataAreaIdColumn] = value; }
        }

        [DataMember]
        [Column(QrCodeColumn)]
        public string QRCODE
        {
            get { return (string)this[QrCodeColumn]; }
            set { this[QrCodeColumn] = value; }
        }

        [DataMember]
        [Column(ReceiptIdColumn)]
        public string RECEIPTID
        {
            get { return (string)this[ReceiptIdColumn]; }
            set { this[ReceiptIdColumn] = value; }
        }

        [DataMember]
        [Column(TransDateColumn)]
        public DateTime TRANSDATE
        {
            get { return (DateTime)this[TransDateColumn]; }
            set { this[TransDateColumn] = value; }
        }

        [DataMember]
        [Column(StatusColumn)]
        public int STATUS
        {
            get { return (int)this[StatusColumn]; }
            set { this[StatusColumn] = value; }
        }

        [DataMember]
        [Column(ErrorColumn)]
        public string ERRORMESSAGE
        {
            get { return (string)this[ErrorColumn]; }
            set { this[ErrorColumn] = value; }
        }
    }
}
