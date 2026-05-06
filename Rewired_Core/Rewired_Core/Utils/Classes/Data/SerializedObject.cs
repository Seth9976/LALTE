using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using Rewired.Utils.Attributes;
using Rewired.Utils.Interfaces;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004BC RID: 1212
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	[Preserve]
	internal sealed class SerializedObject : IEnumerable, IEnumerable<SerializedObject.Field>, IAddValue<object>, IAddKeyValue<string, object>, IExportToXml, IExportToJson
	{
		// Token: 0x060031A0 RID: 12704 RVA: 0x000344AD File Offset: 0x000326AD
		[CustomObfuscation(rename = false)]
		private SerializedObject()
			: this(0)
		{
		}

		// Token: 0x060031A1 RID: 12705 RVA: 0x000344B6 File Offset: 0x000326B6
		private SerializedObject(int A_1)
		{
			this.HqPgRvXbRqUsDgSiWuRphqTbhTidA = SerializedObject.ObjectType.List;
			this.EahQXyedzxhKbwxjQNstuvcvWLcy = new IndexedDictionary<string, SerializedObject.VAmnvnpAZlroEFykwlsJMQxAOaBb>(A_1, true);
		}

		// Token: 0x060031A2 RID: 12706 RVA: 0x000344D2 File Offset: 0x000326D2
		public SerializedObject(Type A_1, SerializedObject.ObjectType A_2)
			: this(A_1, A_2, 0)
		{
		}

		// Token: 0x060031A3 RID: 12707 RVA: 0x000344DD File Offset: 0x000326DD
		public SerializedObject(Type A_1, SerializedObject.ObjectType A_2, int A_3)
			: this(A_3)
		{
			this.KWJUmYdExsQTcpzvZnuPzJrmqOsO = A_1;
			this.objectType = A_2;
		}

		// Token: 0x060031A4 RID: 12708 RVA: 0x000B9888 File Offset: 0x000B7A88
		public SerializedObject(Type A_1, IDictionary<string, object> A_2, SerializedObject.ObjectType A_3)
			: this(A_1, A_3, (A_2 != null) ? A_2.Count : 0)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			foreach (KeyValuePair<string, object> keyValuePair in A_2)
			{
				this.EahQXyedzxhKbwxjQNstuvcvWLcy.Add(keyValuePair.Key, new SerializedObject.VAmnvnpAZlroEFykwlsJMQxAOaBb((keyValuePair.Value != null) ? keyValuePair.Value.GetType() : null, keyValuePair.Value, SerializedObject.FieldOptions.None));
			}
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x060031A5 RID: 12709 RVA: 0x000344F4 File Offset: 0x000326F4
		private bool allowDuplicateKeys
		{
			get
			{
				return this.HqPgRvXbRqUsDgSiWuRphqTbhTidA == SerializedObject.ObjectType.List;
			}
		}

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x060031A6 RID: 12710 RVA: 0x000344FF File Offset: 0x000326FF
		// (set) Token: 0x060031A7 RID: 12711 RVA: 0x00034507 File Offset: 0x00032707
		public SerializedObject.ObjectType objectType
		{
			get
			{
				return this.HqPgRvXbRqUsDgSiWuRphqTbhTidA;
			}
			set
			{
				if (value == this.HqPgRvXbRqUsDgSiWuRphqTbhTidA)
				{
					return;
				}
				this.HqPgRvXbRqUsDgSiWuRphqTbhTidA = value;
				this.EahQXyedzxhKbwxjQNstuvcvWLcy.AllowDuplicateKeys = this.allowDuplicateKeys;
			}
		}

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x060031A8 RID: 12712 RVA: 0x0003452B File Offset: 0x0003272B
		public Type type
		{
			get
			{
				return this.KWJUmYdExsQTcpzvZnuPzJrmqOsO;
			}
		}

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x060031A9 RID: 12713 RVA: 0x00034533 File Offset: 0x00032733
		// (set) Token: 0x060031AA RID: 12714 RVA: 0x0003453B File Offset: 0x0003273B
		public SerializedObject.XmlInfo xmlInfo
		{
			get
			{
				return this.YAXukaCeKCGoeMILtrULyAMUzMud;
			}
			set
			{
				this.YAXukaCeKCGoeMILtrULyAMUzMud = value;
			}
		}

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x060031AB RID: 12715 RVA: 0x00034544 File Offset: 0x00032744
		public int count
		{
			get
			{
				return this.EahQXyedzxhKbwxjQNstuvcvWLcy.Count;
			}
		}

		// Token: 0x17000AE5 RID: 2789
		public SerializedObject.Field this[int index]
		{
			get
			{
				SerializedObject.VAmnvnpAZlroEFykwlsJMQxAOaBb vamnvnpAZlroEFykwlsJMQxAOaBb = this.EahQXyedzxhKbwxjQNstuvcvWLcy[index];
				return new SerializedObject.Field(this.EahQXyedzxhKbwxjQNstuvcvWLcy.GetKeyAt(index), vamnvnpAZlroEFykwlsJMQxAOaBb.tkanFLmeRPeexFzEtxjzudHDkIbNA, vamnvnpAZlroEFykwlsJMQxAOaBb.zFueuHJioSOfecYIjpSncEfZlVjs, vamnvnpAZlroEFykwlsJMQxAOaBb.ltKmisjHGSaqieiwVwNEeKTQayG);
			}
		}

		// Token: 0x060031AD RID: 12717 RVA: 0x00034551 File Offset: 0x00032751
		public void Add<T>(string fieldName, T value, SerializedObject.FieldOptions options = SerializedObject.FieldOptions.None)
		{
			this.Add(typeof(T), fieldName, value, options);
		}

		// Token: 0x060031AE RID: 12718 RVA: 0x000B9964 File Offset: 0x000B7B64
		public void Add(Type type, string fieldName, object value, SerializedObject.FieldOptions options = SerializedObject.FieldOptions.None)
		{
			if (type != null && value != null && type != value.GetType())
			{
				throw new Exception("Type does not match value type.");
			}
			if (string.IsNullOrEmpty(fieldName))
			{
				if (this.HqPgRvXbRqUsDgSiWuRphqTbhTidA != SerializedObject.ObjectType.List)
				{
					throw new ArgumentNullException("fieldName");
				}
				fieldName = "value";
			}
			if (this.allowDuplicateKeys)
			{
				this.EahQXyedzxhKbwxjQNstuvcvWLcy.Add(fieldName, new SerializedObject.VAmnvnpAZlroEFykwlsJMQxAOaBb(type, value, options));
				return;
			}
			if (!this.EahQXyedzxhKbwxjQNstuvcvWLcy.ContainsKey(fieldName))
			{
				this.EahQXyedzxhKbwxjQNstuvcvWLcy.Add(fieldName, new SerializedObject.VAmnvnpAZlroEFykwlsJMQxAOaBb(type, value, options));
				return;
			}
			this.EahQXyedzxhKbwxjQNstuvcvWLcy.SetValue(fieldName, new SerializedObject.VAmnvnpAZlroEFykwlsJMQxAOaBb(type, value, options));
		}

		// Token: 0x060031AF RID: 12719 RVA: 0x0003456B File Offset: 0x0003276B
		public void Add(string fieldName, object value)
		{
			this.Add((value != null) ? value.GetType() : null, fieldName, value, SerializedObject.FieldOptions.None);
		}

		// Token: 0x060031B0 RID: 12720 RVA: 0x00034582 File Offset: 0x00032782
		public bool Remove(string fieldName)
		{
			return !string.IsNullOrEmpty(fieldName) && this.EahQXyedzxhKbwxjQNstuvcvWLcy.Remove(fieldName);
		}

		// Token: 0x060031B1 RID: 12721 RVA: 0x0003459A File Offset: 0x0003279A
		public bool Contains(string fieldName)
		{
			return !string.IsNullOrEmpty(fieldName) && this.EahQXyedzxhKbwxjQNstuvcvWLcy.ContainsKey(fieldName);
		}

		// Token: 0x060031B2 RID: 12722 RVA: 0x000B9A08 File Offset: 0x000B7C08
		public Type GetDataType(string fieldName)
		{
			if (string.IsNullOrEmpty(fieldName))
			{
				return null;
			}
			SerializedObject.VAmnvnpAZlroEFykwlsJMQxAOaBb vamnvnpAZlroEFykwlsJMQxAOaBb;
			if (!this.EahQXyedzxhKbwxjQNstuvcvWLcy.TryGetValue(fieldName, out vamnvnpAZlroEFykwlsJMQxAOaBb))
			{
				return null;
			}
			return vamnvnpAZlroEFykwlsJMQxAOaBb.zFueuHJioSOfecYIjpSncEfZlVjs;
		}

		// Token: 0x060031B3 RID: 12723 RVA: 0x000B9A38 File Offset: 0x000B7C38
		public bool TryGetOriginalValue(string fieldName, out object value)
		{
			value = null;
			if (string.IsNullOrEmpty(fieldName))
			{
				return false;
			}
			SerializedObject.VAmnvnpAZlroEFykwlsJMQxAOaBb vamnvnpAZlroEFykwlsJMQxAOaBb;
			if (!this.EahQXyedzxhKbwxjQNstuvcvWLcy.TryGetValue(fieldName, out vamnvnpAZlroEFykwlsJMQxAOaBb))
			{
				return false;
			}
			value = vamnvnpAZlroEFykwlsJMQxAOaBb.tkanFLmeRPeexFzEtxjzudHDkIbNA;
			return true;
		}

		// Token: 0x060031B4 RID: 12724 RVA: 0x000B9A70 File Offset: 0x000B7C70
		public SerializedObject.Field GetEntry(string fieldName)
		{
			KeyValuePair<string, SerializedObject.VAmnvnpAZlroEFykwlsJMQxAOaBb> entry = this.EahQXyedzxhKbwxjQNstuvcvWLcy.GetEntry(fieldName);
			return new SerializedObject.Field(entry.Key, entry.Value.tkanFLmeRPeexFzEtxjzudHDkIbNA, entry.Value.zFueuHJioSOfecYIjpSncEfZlVjs, entry.Value.ltKmisjHGSaqieiwVwNEeKTQayG);
		}

		// Token: 0x060031B5 RID: 12725 RVA: 0x000B9ABC File Offset: 0x000B7CBC
		public object GetOriginalValue(string fieldName)
		{
			return this.EahQXyedzxhKbwxjQNstuvcvWLcy.GetEntry(fieldName).Value.tkanFLmeRPeexFzEtxjzudHDkIbNA;
		}

		// Token: 0x060031B6 RID: 12726 RVA: 0x000345B2 File Offset: 0x000327B2
		public object GetOriginalValue(int index)
		{
			return this.EahQXyedzxhKbwxjQNstuvcvWLcy[index].tkanFLmeRPeexFzEtxjzudHDkIbNA;
		}

		// Token: 0x060031B7 RID: 12727 RVA: 0x000345C5 File Offset: 0x000327C5
		public T GetOriginalValue<T>(string fieldName)
		{
			return (T)((object)this.GetOriginalValue(fieldName));
		}

		// Token: 0x060031B8 RID: 12728 RVA: 0x000345D3 File Offset: 0x000327D3
		public T GetOriginalValue<T>(int index)
		{
			return (T)((object)this.GetOriginalValue(index));
		}

		// Token: 0x060031B9 RID: 12729 RVA: 0x000B9AE4 File Offset: 0x000B7CE4
		public bool TryGetDeserializedValue<T>(string fieldName, out T value)
		{
			if (string.IsNullOrEmpty(fieldName))
			{
				value = default(T);
				return false;
			}
			SerializedObject.VAmnvnpAZlroEFykwlsJMQxAOaBb vamnvnpAZlroEFykwlsJMQxAOaBb;
			if (!this.EahQXyedzxhKbwxjQNstuvcvWLcy.TryGetValue(fieldName, out vamnvnpAZlroEFykwlsJMQxAOaBb))
			{
				value = default(T);
				return false;
			}
			return SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw<T>(vamnvnpAZlroEFykwlsJMQxAOaBb.tkanFLmeRPeexFzEtxjzudHDkIbNA, out value, 511, CultureInfo.InvariantCulture);
		}

		// Token: 0x060031BA RID: 12730 RVA: 0x000B9B34 File Offset: 0x000B7D34
		public bool TryGetDeserializedValue<T>(int index, out T value)
		{
			if (index > this.EahQXyedzxhKbwxjQNstuvcvWLcy.Count)
			{
				value = default(T);
				return false;
			}
			return SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw<T>(this.EahQXyedzxhKbwxjQNstuvcvWLcy.GetEntryAt(index).Value.tkanFLmeRPeexFzEtxjzudHDkIbNA, out value, 511, CultureInfo.InvariantCulture);
		}

		// Token: 0x060031BB RID: 12731 RVA: 0x000B9B84 File Offset: 0x000B7D84
		public bool TryGetDeserializedValueByRef<T>(string fieldName, ref T value)
		{
			if (string.IsNullOrEmpty(fieldName))
			{
				return false;
			}
			T t;
			if (!this.TryGetDeserializedValue<T>(fieldName, out t))
			{
				return false;
			}
			value = t;
			return true;
		}

		// Token: 0x060031BC RID: 12732 RVA: 0x000B9BB0 File Offset: 0x000B7DB0
		public bool TryGetDeserializedValueByRef<T>(int index, ref T value)
		{
			if (index > this.EahQXyedzxhKbwxjQNstuvcvWLcy.Count)
			{
				return false;
			}
			T t;
			if (!this.TryGetDeserializedValue<T>(index, out t))
			{
				return false;
			}
			value = t;
			return true;
		}

		// Token: 0x060031BD RID: 12733 RVA: 0x000B9BE4 File Offset: 0x000B7DE4
		public string ToXmlString(bool writeDocumentTag)
		{
			if (this.YAXukaCeKCGoeMILtrULyAMUzMud == null)
			{
				throw new Exception("XmlInfo is null. Cannot write Xml without XmlInfo.");
			}
			string text = string.Empty;
			using (StringWriter stringWriter = new StringWriter())
			{
				using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter))
				{
					if (writeDocumentTag)
					{
						xmlWriter.WriteStartDocument();
					}
					this.djTnJTfrdwPdxBgdeGUUfKVtlchQA(xmlWriter);
					xmlWriter.Flush();
				}
				text = stringWriter.ToString();
			}
			return text;
		}

		// Token: 0x060031BE RID: 12734 RVA: 0x000345E1 File Offset: 0x000327E1
		public string ToJsonString()
		{
			return JsonWriter.ToJson(this);
		}

		// Token: 0x060031BF RID: 12735 RVA: 0x000B9C6C File Offset: 0x000B7E6C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("count = ");
			stringBuilder.Append(this.count.ToString());
			stringBuilder.Append("\n");
			stringBuilder.Append("type = ");
			stringBuilder.Append((this.KWJUmYdExsQTcpzvZnuPzJrmqOsO != null) ? this.KWJUmYdExsQTcpzvZnuPzJrmqOsO.Name : "NULL\n");
			stringBuilder.Append("objectType = ");
			stringBuilder.Append(this.HqPgRvXbRqUsDgSiWuRphqTbhTidA.ToString());
			stringBuilder.Append("\n");
			stringBuilder.Append("xmlInfo = ");
			stringBuilder.Append((this.YAXukaCeKCGoeMILtrULyAMUzMud != null) ? this.YAXukaCeKCGoeMILtrULyAMUzMud.ToString() : "NULL\n");
			stringBuilder.Append("\n");
			for (int i = 0; i < this.EahQXyedzxhKbwxjQNstuvcvWLcy.Count; i++)
			{
				string keyAt = this.EahQXyedzxhKbwxjQNstuvcvWLcy.GetKeyAt(i);
				stringBuilder.Append("key = ");
				stringBuilder.Append((keyAt != null) ? keyAt : "NULL");
				stringBuilder.Append(", value = ");
				stringBuilder.Append(this.EahQXyedzxhKbwxjQNstuvcvWLcy[i].ToString());
				stringBuilder.Append("\n");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060031C0 RID: 12736 RVA: 0x000345E9 File Offset: 0x000327E9
		private void djTnJTfrdwPdxBgdeGUUfKVtlchQA(XmlWriter A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("writer");
			}
			A_1.WriteStartElement(this.type.Name, "http://guavaman.com/rewired");
			this.BZfVKXVMDzDnPOJypgtbcPobTYrsA(A_1);
			A_1.WriteEndElement();
		}

		// Token: 0x060031C1 RID: 12737 RVA: 0x000B9DC4 File Offset: 0x000B7FC4
		private void BZfVKXVMDzDnPOJypgtbcPobTYrsA(XmlWriter A_1)
		{
			int num = ((this.xmlInfo != null) ? this.xmlInfo.attributes.Count : 0);
			for (int i = 0; i < num; i++)
			{
				SerializedObject.XmlInfo.RUfcISggWVSXsmvtrTbxvdOpIJBK rufcISggWVSXsmvtrTbxvdOpIJBK = this.xmlInfo.attributes[i];
				if (!(rufcISggWVSXsmvtrTbxvdOpIJBK is SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas))
				{
					throw new NotImplementedException();
				}
				SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas qVWOrqoFjiwaGGvztqCrYKekvqas = rufcISggWVSXsmvtrTbxvdOpIJBK as SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas;
				if (!string.IsNullOrEmpty(qVWOrqoFjiwaGGvztqCrYKekvqas.jSQaoMdUbcZHdjuyEZNmSRNtEtrCb))
				{
					A_1.WriteAttributeString(qVWOrqoFjiwaGGvztqCrYKekvqas.jSQaoMdUbcZHdjuyEZNmSRNtEtrCb, qVWOrqoFjiwaGGvztqCrYKekvqas.RIvUnhOoLgGRqvqnaPPwnhzDAlHn, qVWOrqoFjiwaGGvztqCrYKekvqas.ShvZpgLDzWtPyvvsPCGDGlWtqlYc, qVWOrqoFjiwaGGvztqCrYKekvqas.tkanFLmeRPeexFzEtxjzudHDkIbNA);
				}
				else if (!string.IsNullOrEmpty(qVWOrqoFjiwaGGvztqCrYKekvqas.ShvZpgLDzWtPyvvsPCGDGlWtqlYc))
				{
					A_1.WriteAttributeString(qVWOrqoFjiwaGGvztqCrYKekvqas.RIvUnhOoLgGRqvqnaPPwnhzDAlHn, qVWOrqoFjiwaGGvztqCrYKekvqas.ShvZpgLDzWtPyvvsPCGDGlWtqlYc, qVWOrqoFjiwaGGvztqCrYKekvqas.tkanFLmeRPeexFzEtxjzudHDkIbNA);
				}
				else
				{
					A_1.WriteAttributeString(qVWOrqoFjiwaGGvztqCrYKekvqas.RIvUnhOoLgGRqvqnaPPwnhzDAlHn, qVWOrqoFjiwaGGvztqCrYKekvqas.tkanFLmeRPeexFzEtxjzudHDkIbNA);
				}
			}
			for (int j = 0; j < this.count; j++)
			{
				SerializedObject.VAmnvnpAZlroEFykwlsJMQxAOaBb vamnvnpAZlroEFykwlsJMQxAOaBb = this.EahQXyedzxhKbwxjQNstuvcvWLcy[j];
				string text = this.EahQXyedzxhKbwxjQNstuvcvWLcy.GetKeyAt(j);
				if ((vamnvnpAZlroEFykwlsJMQxAOaBb.ltKmisjHGSaqieiwVwNEeKTQayG & SerializedObject.FieldOptions.ExculdeFromXml) == SerializedObject.FieldOptions.None)
				{
					if (string.IsNullOrEmpty(text))
					{
						if (vamnvnpAZlroEFykwlsJMQxAOaBb.zFueuHJioSOfecYIjpSncEfZlVjs != null)
						{
							text = vamnvnpAZlroEFykwlsJMQxAOaBb.GetType().Name;
						}
						else if (vamnvnpAZlroEFykwlsJMQxAOaBb.tkanFLmeRPeexFzEtxjzudHDkIbNA != null)
						{
							text = vamnvnpAZlroEFykwlsJMQxAOaBb.tkanFLmeRPeexFzEtxjzudHDkIbNA.GetType().Name;
						}
						else
						{
							text = "value";
						}
					}
					SerializationTools.WriteXmlElement(A_1, text, vamnvnpAZlroEFykwlsJMQxAOaBb.tkanFLmeRPeexFzEtxjzudHDkIbNA);
				}
			}
		}

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x060031C2 RID: 12738 RVA: 0x0001301E File Offset: 0x0001121E
		bool IExportToXml.writesOwnElementTag
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060031C3 RID: 12739 RVA: 0x0003461C File Offset: 0x0003281C
		void IExportToXml.vyahDapsTgXlwKdqsOaaTPUeIgM(XmlWriter A_1)
		{
			this.djTnJTfrdwPdxBgdeGUUfKVtlchQA(A_1);
		}

		// Token: 0x060031C4 RID: 12740 RVA: 0x000B9F30 File Offset: 0x000B8130
		void IExportToJson.jNeeDifbmDUkgVNtCWAMuEyPjYzeA(StringBuilder A_1, Action<StringBuilder, object> A_2)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("stringBuilder");
			}
			if (A_2 == null)
			{
				throw new ArgumentNullException("appendValueDelegate");
			}
			int count = this.EahQXyedzxhKbwxjQNstuvcvWLcy.Count;
			if (this.EahQXyedzxhKbwxjQNstuvcvWLcy.ContainsDuplicateKeys)
			{
				A_1.Append('[');
				bool flag = true;
				for (int i = 0; i < count; i++)
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						A_1.Append(',');
					}
					A_2.Invoke(A_1, this.EahQXyedzxhKbwxjQNstuvcvWLcy[i].tkanFLmeRPeexFzEtxjzudHDkIbNA);
				}
				A_1.Append(']');
				return;
			}
			A_1.Append('{');
			bool flag2 = true;
			for (int j = 0; j < count; j++)
			{
				if (flag2)
				{
					flag2 = false;
				}
				else
				{
					A_1.Append(',');
				}
				SerializedObject.VAmnvnpAZlroEFykwlsJMQxAOaBb vamnvnpAZlroEFykwlsJMQxAOaBb = this.EahQXyedzxhKbwxjQNstuvcvWLcy[j];
				string text = this.EahQXyedzxhKbwxjQNstuvcvWLcy.GetKeyAt(j);
				if (string.IsNullOrEmpty(text))
				{
					text = j.ToString();
				}
				A_1.Append('"');
				A_1.Append(text);
				A_1.Append("\":");
				A_2.Invoke(A_1, vamnvnpAZlroEFykwlsJMQxAOaBb.tkanFLmeRPeexFzEtxjzudHDkIbNA);
			}
			A_1.Append('}');
		}

		// Token: 0x060031C5 RID: 12741 RVA: 0x00034625 File Offset: 0x00032825
		void IAddValue<object>.Add(object A_1)
		{
			this.Add(null, A_1);
		}

		// Token: 0x060031C6 RID: 12742 RVA: 0x0003462F File Offset: 0x0003282F
		void IAddKeyValue<string, object>.Add(string A_1, object A_2)
		{
			this.Add(A_1, A_2);
		}

		// Token: 0x060031C7 RID: 12743 RVA: 0x00034639 File Offset: 0x00032839
		IEnumerator<SerializedObject.Field> IEnumerable<SerializedObject.Field>.GetEnumerator()
		{
			return new SerializedObject.Enumerator(this.EahQXyedzxhKbwxjQNstuvcvWLcy);
		}

		// Token: 0x060031C8 RID: 12744 RVA: 0x00034639 File Offset: 0x00032839
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new SerializedObject.Enumerator(this.EahQXyedzxhKbwxjQNstuvcvWLcy);
		}

		// Token: 0x060031C9 RID: 12745 RVA: 0x000BA04C File Offset: 0x000B824C
		private static bool CZVrFlxqWCnbtDsQBKVJjiTGwmcw<\u0001>(object A_0, out \u0001 A_1, NumberStyles A_2 = 511, CultureInfo A_3 = null)
		{
			object obj;
			if (!SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw(typeof(\u0001), A_0, out obj, A_2, A_3))
			{
				A_1 = default(\u0001);
				return false;
			}
			A_1 = (\u0001)((object)obj);
			return true;
		}

		// Token: 0x060031CA RID: 12746 RVA: 0x000BA088 File Offset: 0x000B8288
		private static bool CZVrFlxqWCnbtDsQBKVJjiTGwmcw(Type A_0, object A_1, out object A_2, NumberStyles A_3 = 511, CultureInfo A_4 = null)
		{
			A_2 = null;
			if (A_1 == null)
			{
				if (A_0 == typeof(string))
				{
					A_2 = string.Empty;
					return true;
				}
				return !ReflectionTools.IsValueType(A_0) || Nullable.GetUnderlyingType(A_0) != null;
			}
			else
			{
				Type type = A_1.GetType();
				if (A_0 == type)
				{
					A_2 = A_1;
					return true;
				}
				try
				{
					if (A_0 == typeof(string))
					{
						A_2 = A_1.ToString();
						return true;
					}
					if (A_0 == typeof(int))
					{
						if (type == typeof(float))
						{
							A_2 = (int)((float)A_1);
						}
						else if (type == typeof(uint))
						{
							A_2 = (int)((uint)A_1);
						}
						else if (type == typeof(long))
						{
							A_2 = (int)((long)A_1);
						}
						else if (type == typeof(ulong))
						{
							A_2 = (int)((ulong)A_1);
						}
						else if (type == typeof(double))
						{
							A_2 = (int)((double)A_1);
						}
						else if (type == typeof(decimal))
						{
							A_2 = (int)((decimal)A_1);
						}
						else if (type == typeof(short))
						{
							A_2 = (int)((short)A_1);
						}
						else if (type == typeof(ushort))
						{
							A_2 = (int)((ushort)A_1);
						}
						else if (type == typeof(byte))
						{
							A_2 = (int)((byte)A_1);
						}
						else if (type == typeof(sbyte))
						{
							A_2 = (int)((sbyte)A_1);
						}
						else
						{
							if (type != typeof(string))
							{
								return false;
							}
							int num;
							if (A_4 != null)
							{
								if (!int.TryParse(A_1.ToString(), A_3, A_4, ref num))
								{
									return false;
								}
							}
							else if (!int.TryParse(A_1.ToString(), ref num))
							{
								return false;
							}
							A_2 = num;
						}
						return true;
					}
					if (A_0 == typeof(float))
					{
						if (type == typeof(int))
						{
							A_2 = (float)((int)A_1);
						}
						else if (type == typeof(uint))
						{
							A_2 = (uint)A_1;
						}
						else if (type == typeof(long))
						{
							A_2 = (float)((long)A_1);
						}
						else if (type == typeof(ulong))
						{
							A_2 = (ulong)A_1;
						}
						else if (type == typeof(double))
						{
							A_2 = (float)((double)A_1);
						}
						else if (type == typeof(decimal))
						{
							A_2 = (float)((decimal)A_1);
						}
						else if (type == typeof(short))
						{
							A_2 = (float)((short)A_1);
						}
						else if (type == typeof(ushort))
						{
							A_2 = (float)((ushort)A_1);
						}
						else if (type == typeof(byte))
						{
							A_2 = (float)((byte)A_1);
						}
						else if (type == typeof(sbyte))
						{
							A_2 = (float)((sbyte)A_1);
						}
						else
						{
							if (type != typeof(string))
							{
								return false;
							}
							float num2;
							if (A_4 != null)
							{
								if (!float.TryParse(A_1.ToString(), A_3, A_4, ref num2))
								{
									return false;
								}
							}
							else if (!float.TryParse(A_1.ToString(), ref num2))
							{
								return false;
							}
							A_2 = num2;
						}
						return true;
					}
					if (ReflectionTools.IsEnum(A_0))
					{
						object obj;
						if (SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw(ReflectionTools.GetUnderlyingEnumType(A_0), A_1, out obj, A_3, A_4))
						{
							A_2 = Enum.ToObject(A_0, obj);
							return true;
						}
						if (type != typeof(string))
						{
							goto IL_1CB9;
						}
						try
						{
							A_2 = Enum.Parse(A_0, (string)A_1, true);
							return true;
						}
						catch
						{
							A_2 = null;
							return false;
						}
					}
					if (A_0 == typeof(uint))
					{
						if (type == typeof(int))
						{
							A_2 = (uint)((int)A_1);
						}
						else if (type == typeof(float))
						{
							A_2 = (uint)((float)A_1);
						}
						else if (type == typeof(long))
						{
							A_2 = (uint)((long)A_1);
						}
						else if (type == typeof(ulong))
						{
							A_2 = (uint)((ulong)A_1);
						}
						else if (type == typeof(double))
						{
							A_2 = (uint)((double)A_1);
						}
						else if (type == typeof(decimal))
						{
							A_2 = (uint)((decimal)A_1);
						}
						else if (type == typeof(short))
						{
							A_2 = (uint)((short)A_1);
						}
						else if (type == typeof(ushort))
						{
							A_2 = (uint)((ushort)A_1);
						}
						else if (type == typeof(byte))
						{
							A_2 = (uint)((byte)A_1);
						}
						else if (type == typeof(sbyte))
						{
							A_2 = (uint)((sbyte)A_1);
						}
						else
						{
							if (type != typeof(string))
							{
								return false;
							}
							uint num3;
							if (A_4 != null)
							{
								if (!uint.TryParse(A_1.ToString(), A_3, A_4, ref num3))
								{
									return false;
								}
							}
							else if (!uint.TryParse(A_1.ToString(), ref num3))
							{
								return false;
							}
							A_2 = num3;
						}
						return true;
					}
					if (A_0 == typeof(double))
					{
						if (type == typeof(float))
						{
							A_2 = (double)((float)A_1);
						}
						else if (type == typeof(int))
						{
							A_2 = (double)((int)A_1);
						}
						else if (type == typeof(uint))
						{
							A_2 = (uint)A_1;
						}
						else if (type == typeof(long))
						{
							A_2 = (double)((long)A_1);
						}
						else if (type == typeof(ulong))
						{
							A_2 = (ulong)A_1;
						}
						else if (type == typeof(short))
						{
							A_2 = (double)((short)A_1);
						}
						else if (type == typeof(ushort))
						{
							A_2 = (double)((ushort)A_1);
						}
						else if (type == typeof(byte))
						{
							A_2 = (double)((byte)A_1);
						}
						else if (type == typeof(sbyte))
						{
							A_2 = (double)((sbyte)A_1);
						}
						else if (type == typeof(decimal))
						{
							A_2 = (double)((decimal)A_1);
						}
						else
						{
							if (type != typeof(string))
							{
								return false;
							}
							double num4;
							if (A_4 != null)
							{
								if (!double.TryParse(A_1.ToString(), A_3, A_4, ref num4))
								{
									return false;
								}
							}
							else if (!double.TryParse(A_1.ToString(), ref num4))
							{
								return false;
							}
							A_2 = num4;
						}
						return true;
					}
					if (A_0 == typeof(bool))
					{
						if (type == typeof(int))
						{
							A_2 = (int)A_1 > 0;
						}
						else if (type == typeof(float))
						{
							A_2 = (float)A_1 > 0f;
						}
						else if (type == typeof(uint))
						{
							A_2 = (uint)A_1 > 0U;
						}
						else if (type == typeof(long))
						{
							A_2 = (long)A_1 > 0L;
						}
						else if (type == typeof(ulong))
						{
							A_2 = (ulong)A_1 > 0UL;
						}
						else if (type == typeof(double))
						{
							A_2 = (double)A_1 > 0.0;
						}
						else if (type == typeof(decimal))
						{
							A_2 = (decimal)A_1 > 0m;
						}
						else if (type == typeof(short))
						{
							A_2 = (short)A_1 > 0;
						}
						else if (type == typeof(ushort))
						{
							A_2 = (ushort)A_1 > 0;
						}
						else if (type == typeof(byte))
						{
							A_2 = (byte)A_1 > 0;
						}
						else if (type == typeof(sbyte))
						{
							A_2 = (sbyte)A_1 > 0;
						}
						else
						{
							if (type != typeof(string))
							{
								return false;
							}
							if (string.Equals((string)A_1, "true", 5))
							{
								A_2 = true;
							}
							else
							{
								if (!string.Equals((string)A_1, "false", 5))
								{
									return false;
								}
								A_2 = false;
							}
						}
						return true;
					}
					if (A_0 == typeof(long))
					{
						if (type == typeof(int))
						{
							A_2 = (long)((int)A_1);
						}
						else if (type == typeof(ulong))
						{
							A_2 = (long)((ulong)A_1);
						}
						else if (type == typeof(float))
						{
							A_2 = (long)((float)A_1);
						}
						else if (type == typeof(uint))
						{
							A_2 = (long)((ulong)((uint)A_1));
						}
						else if (type == typeof(double))
						{
							A_2 = (long)((double)A_1);
						}
						else if (type == typeof(decimal))
						{
							A_2 = (long)((decimal)A_1);
						}
						else if (type == typeof(short))
						{
							A_2 = (long)((short)A_1);
						}
						else if (type == typeof(ushort))
						{
							A_2 = (long)((ulong)((ushort)A_1));
						}
						else if (type == typeof(byte))
						{
							A_2 = (long)((ulong)((byte)A_1));
						}
						else if (type == typeof(sbyte))
						{
							A_2 = (long)((sbyte)A_1);
						}
						else
						{
							if (type != typeof(string))
							{
								return false;
							}
							long num5;
							if (A_4 != null)
							{
								if (!long.TryParse(A_1.ToString(), A_3, A_4, ref num5))
								{
									return false;
								}
							}
							else if (!long.TryParse(A_1.ToString(), ref num5))
							{
								return false;
							}
							A_2 = num5;
						}
						return true;
					}
					if (A_0 == typeof(ulong))
					{
						if (type == typeof(long))
						{
							A_2 = (ulong)((long)A_1);
						}
						else if (type == typeof(int))
						{
							A_2 = (ulong)((long)((int)A_1));
						}
						else if (type == typeof(float))
						{
							A_2 = (ulong)((float)A_1);
						}
						else if (type == typeof(uint))
						{
							A_2 = (ulong)((uint)A_1);
						}
						else if (type == typeof(double))
						{
							A_2 = (ulong)((double)A_1);
						}
						else if (type == typeof(decimal))
						{
							A_2 = (ulong)((decimal)A_1);
						}
						else if (type == typeof(short))
						{
							A_2 = (ulong)((long)((short)A_1));
						}
						else if (type == typeof(ushort))
						{
							A_2 = (ulong)((ushort)A_1);
						}
						else if (type == typeof(byte))
						{
							A_2 = (ulong)((byte)A_1);
						}
						else if (type == typeof(sbyte))
						{
							A_2 = (ulong)((long)((sbyte)A_1));
						}
						else
						{
							if (type != typeof(string))
							{
								return false;
							}
							ulong num6;
							if (A_4 != null)
							{
								if (!ulong.TryParse(A_1.ToString(), A_3, A_4, ref num6))
								{
									return false;
								}
							}
							else if (!ulong.TryParse(A_1.ToString(), ref num6))
							{
								return false;
							}
							A_2 = num6;
						}
						return true;
					}
					if (A_0 == typeof(short))
					{
						if (type == typeof(ushort))
						{
							A_2 = (short)((ushort)A_1);
						}
						else if (type == typeof(int))
						{
							A_2 = (short)((int)A_1);
						}
						else if (type == typeof(uint))
						{
							A_2 = (short)((uint)A_1);
						}
						else if (type == typeof(long))
						{
							A_2 = (short)((long)A_1);
						}
						else if (type == typeof(ulong))
						{
							A_2 = (short)((ulong)A_1);
						}
						else if (type == typeof(float))
						{
							A_2 = (short)((float)A_1);
						}
						else if (type == typeof(double))
						{
							A_2 = (short)((double)A_1);
						}
						else if (type == typeof(decimal))
						{
							A_2 = (short)((decimal)A_1);
						}
						else if (type == typeof(byte))
						{
							A_2 = (short)((byte)A_1);
						}
						else if (type == typeof(sbyte))
						{
							A_2 = (short)((sbyte)A_1);
						}
						else
						{
							if (type != typeof(string))
							{
								return false;
							}
							short num7;
							if (A_4 != null)
							{
								if (!short.TryParse(A_1.ToString(), A_3, A_4, ref num7))
								{
									return false;
								}
							}
							else if (!short.TryParse(A_1.ToString(), ref num7))
							{
								return false;
							}
							A_2 = num7;
						}
						return true;
					}
					if (A_0 == typeof(ushort))
					{
						if (type == typeof(short))
						{
							A_2 = (ushort)((short)A_1);
						}
						else if (type == typeof(int))
						{
							A_2 = (ushort)((int)A_1);
						}
						else if (type == typeof(uint))
						{
							A_2 = (ushort)((uint)A_1);
						}
						else if (type == typeof(long))
						{
							A_2 = (ushort)((long)A_1);
						}
						else if (type == typeof(ulong))
						{
							A_2 = (ushort)((ulong)A_1);
						}
						else if (type == typeof(float))
						{
							A_2 = (ushort)((float)A_1);
						}
						else if (type == typeof(double))
						{
							A_2 = (ushort)((double)A_1);
						}
						else if (type == typeof(decimal))
						{
							A_2 = (ushort)((decimal)A_1);
						}
						else if (type == typeof(byte))
						{
							A_2 = (ushort)((byte)A_1);
						}
						else if (type == typeof(sbyte))
						{
							A_2 = (ushort)((sbyte)A_1);
						}
						else
						{
							if (type != typeof(string))
							{
								return false;
							}
							ushort num8;
							if (A_4 != null)
							{
								if (!ushort.TryParse(A_1.ToString(), A_3, A_4, ref num8))
								{
									return false;
								}
							}
							else if (!ushort.TryParse(A_1.ToString(), ref num8))
							{
								return false;
							}
							A_2 = num8;
						}
						return true;
					}
					if (A_0 == typeof(byte))
					{
						if (type == typeof(sbyte))
						{
							A_2 = (byte)((sbyte)A_1);
						}
						else if (type == typeof(int))
						{
							A_2 = (byte)((int)A_1);
						}
						else if (type == typeof(uint))
						{
							A_2 = (byte)((uint)A_1);
						}
						else if (type == typeof(long))
						{
							A_2 = (byte)((long)A_1);
						}
						else if (type == typeof(ulong))
						{
							A_2 = (byte)((ulong)A_1);
						}
						else if (type == typeof(float))
						{
							A_2 = (byte)((float)A_1);
						}
						else if (type == typeof(double))
						{
							A_2 = (byte)((double)A_1);
						}
						else if (type == typeof(decimal))
						{
							A_2 = (byte)((decimal)A_1);
						}
						else if (type == typeof(short))
						{
							A_2 = (byte)((short)A_1);
						}
						else if (type == typeof(ushort))
						{
							A_2 = (byte)((ushort)A_1);
						}
						else
						{
							if (type != typeof(string))
							{
								return false;
							}
							byte b;
							if (A_4 != null)
							{
								if (!byte.TryParse(A_1.ToString(), A_3, A_4, ref b))
								{
									return false;
								}
							}
							else if (!byte.TryParse(A_1.ToString(), ref b))
							{
								return false;
							}
							A_2 = b;
						}
						return true;
					}
					if (A_0 == typeof(sbyte))
					{
						if (type == typeof(byte))
						{
							A_2 = (sbyte)((byte)A_1);
						}
						else if (type == typeof(int))
						{
							A_2 = (sbyte)((int)A_1);
						}
						else if (type == typeof(uint))
						{
							A_2 = (sbyte)((uint)A_1);
						}
						else if (type == typeof(long))
						{
							A_2 = (sbyte)((long)A_1);
						}
						else if (type == typeof(ulong))
						{
							A_2 = (sbyte)((ulong)A_1);
						}
						else if (type == typeof(float))
						{
							A_2 = (sbyte)((float)A_1);
						}
						else if (type == typeof(double))
						{
							A_2 = (sbyte)((double)A_1);
						}
						else if (type == typeof(decimal))
						{
							A_2 = (sbyte)((decimal)A_1);
						}
						else if (type == typeof(short))
						{
							A_2 = (sbyte)((short)A_1);
						}
						else if (type == typeof(ushort))
						{
							A_2 = (sbyte)((ushort)A_1);
						}
						else
						{
							if (type != typeof(string))
							{
								return false;
							}
							sbyte b2;
							if (A_4 != null)
							{
								if (!sbyte.TryParse(A_1.ToString(), A_3, A_4, ref b2))
								{
									return false;
								}
							}
							else if (!sbyte.TryParse(A_1.ToString(), ref b2))
							{
								return false;
							}
							A_2 = b2;
						}
						return true;
					}
					if (A_0 == typeof(decimal))
					{
						if (type == typeof(float))
						{
							A_2 = (decimal)((float)A_1);
						}
						else if (type == typeof(double))
						{
							A_2 = (decimal)((double)A_1);
						}
						else if (type == typeof(int))
						{
							A_2 = (int)A_1;
						}
						else if (type == typeof(long))
						{
							A_2 = (long)A_1;
						}
						else if (type == typeof(uint))
						{
							A_2 = (uint)A_1;
						}
						else if (type == typeof(ulong))
						{
							A_2 = (ulong)A_1;
						}
						else if (type == typeof(short))
						{
							A_2 = (short)A_1;
						}
						else if (type == typeof(ushort))
						{
							A_2 = (ushort)A_1;
						}
						else if (type == typeof(byte))
						{
							A_2 = (byte)A_1;
						}
						else if (type == typeof(sbyte))
						{
							A_2 = (sbyte)A_1;
						}
						else
						{
							if (type != typeof(string))
							{
								return false;
							}
							decimal num9;
							if (A_4 != null)
							{
								if (!decimal.TryParse(A_1.ToString(), A_3, A_4, ref num9))
								{
									return false;
								}
							}
							else if (!decimal.TryParse(A_1.ToString(), ref num9))
							{
								return false;
							}
							A_2 = num9;
						}
						return true;
					}
					if (A_0 == typeof(char))
					{
						A_2 = A_1.ToString();
						return true;
					}
					if (A_0 == typeof(Guid))
					{
						if (type == typeof(string))
						{
							A_2 = StringTools.ToGuid((string)A_1);
							return true;
						}
						return false;
					}
					else if (ReflectionTools.IsArray(A_0))
					{
						Type elementType = A_0.GetElementType();
						if (ReflectionTools.DoesTypeImplement(type, typeof(SerializedObject)))
						{
							SerializedObject serializedObject = A_1 as SerializedObject;
							if (serializedObject == null)
							{
								return false;
							}
							Array array = Array.CreateInstance(elementType, serializedObject.count);
							for (int i = 0; i < serializedObject.count; i++)
							{
								object obj2;
								if (SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw(elementType, serializedObject[i].value, out obj2, A_3, A_4))
								{
									array.SetValue(obj2, i);
								}
							}
							A_2 = array;
							return true;
						}
						else if (ReflectionTools.DoesTypeImplement(type, typeof(IReadOnlyList)))
						{
							IReadOnlyList readOnlyList = A_1 as IReadOnlyList;
							if (readOnlyList == null)
							{
								return false;
							}
							Array array2 = Array.CreateInstance(elementType, readOnlyList.Count);
							for (int j = 0; j < readOnlyList.Count; j++)
							{
								object obj3;
								if (SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw(elementType, readOnlyList[j], out obj3, A_3, A_4))
								{
									array2.SetValue(obj3, j);
								}
							}
							A_2 = array2;
							return true;
						}
						else if (ReflectionTools.DoesTypeImplement(type, typeof(IList)))
						{
							IList list = A_1 as IList;
							if (list == null)
							{
								return false;
							}
							Array array3 = Array.CreateInstance(elementType, list.Count);
							for (int k = 0; k < list.Count; k++)
							{
								object obj4;
								if (SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw(elementType, list[k], out obj4, A_3, A_4))
								{
									array3.SetValue(obj4, k);
								}
							}
							A_2 = array3;
							return true;
						}
						else
						{
							if (ReflectionTools.DoesTypeImplement(type, typeof(Array)))
							{
								Array array4 = A_1 as Array;
								Array array5 = Array.CreateInstance(elementType, array4.Length);
								for (int l = 0; l < array4.Length; l++)
								{
									object obj5;
									if (SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw(elementType, array4.GetValue(l), out obj5, A_3, A_4))
									{
										array5.SetValue(obj5, l);
									}
								}
								A_2 = array5;
								return true;
							}
							if (ReflectionTools.DoesTypeImplement(type, typeof(IDictionary)))
							{
								Type type2 = ReflectionTools.GetGenericArguments(A_0)[1];
								IDictionary dictionary = A_1 as IDictionary;
								Array array6 = Array.CreateInstance(elementType, dictionary.Count);
								int num10 = 0;
								foreach (object obj6 in dictionary.Values)
								{
									object obj7;
									if (SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw(type2, obj6, out obj7, A_3, A_4))
									{
										array6.SetValue(obj7, num10);
										num10++;
									}
								}
								A_2 = array6;
								return true;
							}
							if (ReflectionTools.DoesTypeImplement(type, typeof(ICollection)))
							{
								ICollection collection = A_1 as ICollection;
								Array array7 = Array.CreateInstance(elementType, collection.Count);
								int num11 = 0;
								foreach (object obj8 in collection)
								{
									object obj9;
									if (SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw(elementType, obj8, out obj9, A_3, A_4))
									{
										array7.SetValue(obj9, num11);
										num11++;
									}
								}
								A_2 = array7;
								return true;
							}
							if (ReflectionTools.DoesTypeImplement(type, typeof(IEnumerable)))
							{
								IEnumerable enumerable = A_1 as IEnumerable;
								int num12 = 0;
								foreach (object obj10 in enumerable)
								{
									num12++;
								}
								Array array8 = Array.CreateInstance(elementType, num12);
								int num13 = 0;
								foreach (object obj11 in enumerable)
								{
									object obj12;
									if (SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw(elementType, obj11, out obj12, A_3, A_4))
									{
										array8.SetValue(obj12, num13);
										num13++;
									}
								}
								A_2 = array8;
								return true;
							}
							return false;
						}
					}
					else if (ReflectionTools.IsGenericType(A_0))
					{
						Type genericTypeDefinition = A_0.GetGenericTypeDefinition();
						if (ReflectionTools.DoesTypeImplement(A_0, typeof(IList)))
						{
							Type type3 = ReflectionTools.GetGenericArguments(A_0)[0];
							if (ReflectionTools.DoesTypeImplement(type, typeof(SerializedObject)))
							{
								SerializedObject serializedObject2 = A_1 as SerializedObject;
								IList list2 = (IList)Factory.CreateInstance(genericTypeDefinition.MakeGenericType(new Type[] { type3 }), null);
								for (int m = 0; m < serializedObject2.count; m++)
								{
									object obj13;
									if (SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw(type3, serializedObject2[m].value, out obj13, A_3, A_4))
									{
										list2.Add(obj13);
									}
								}
								A_2 = list2;
								return true;
							}
							if (ReflectionTools.DoesTypeImplement(type, typeof(IReadOnlyList)))
							{
								IReadOnlyList readOnlyList2 = A_1 as IReadOnlyList;
								IList list3 = (IList)Factory.CreateInstance(genericTypeDefinition.MakeGenericType(new Type[] { type3 }), null);
								for (int n = 0; n < readOnlyList2.Count; n++)
								{
									object obj14;
									if (SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw(type3, readOnlyList2[n], out obj14, A_3, A_4))
									{
										list3.Add(obj14);
									}
								}
								A_2 = list3;
								return true;
							}
							if (ReflectionTools.DoesTypeImplement(type, typeof(IList)))
							{
								IList list4 = A_1 as IList;
								IList list5 = (IList)Factory.CreateInstance(genericTypeDefinition.MakeGenericType(new Type[] { type3 }), null);
								for (int num14 = 0; num14 < list4.Count; num14++)
								{
									object obj15;
									if (SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw(type3, list4[num14], out obj15, A_3, A_4))
									{
										list5.Add(obj15);
									}
								}
								A_2 = list5;
								return true;
							}
							if (ReflectionTools.DoesTypeImplement(type, typeof(Array)))
							{
								Array array9 = A_1 as Array;
								IList list6 = (IList)Factory.CreateInstance(genericTypeDefinition.MakeGenericType(new Type[] { type3 }), null);
								for (int num15 = 0; num15 < array9.Length; num15++)
								{
									object obj16;
									if (SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw(type3, array9.GetValue(num15), out obj16, A_3, A_4))
									{
										list6.Add(obj16);
									}
								}
								A_2 = list6;
								return true;
							}
							if (ReflectionTools.DoesTypeImplement(type, typeof(IEnumerable)))
							{
								IEnumerable enumerable2 = A_1 as IEnumerable;
								IList list7 = (IList)Factory.CreateInstance(genericTypeDefinition.MakeGenericType(new Type[] { type3 }), null);
								foreach (object obj17 in enumerable2)
								{
									object obj18;
									if (SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw(type3, obj17, out obj18, A_3, A_4))
									{
										list7.Add(obj18);
									}
								}
								A_2 = list7;
								return true;
							}
						}
						else if (ReflectionTools.DoesTypeImplement(genericTypeDefinition, typeof(IDictionary)))
						{
							Type[] genericArguments = ReflectionTools.GetGenericArguments(A_0);
							Type type4 = genericArguments[0];
							Type type5 = genericArguments[1];
							IDictionary dictionary2 = A_1 as IDictionary;
							if (dictionary2 == null)
							{
								return false;
							}
							IDictionary dictionary3 = (IDictionary)Factory.CreateInstance(genericTypeDefinition.MakeGenericType(new Type[] { type4, type5 }), null);
							foreach (object obj19 in dictionary2.Keys)
							{
								object obj20;
								object obj21;
								if (SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw(type4, obj19, out obj20, A_3, A_4) && SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw(type5, dictionary2[obj19], out obj21, A_3, A_4))
								{
									dictionary3.Add(obj20, obj21);
								}
							}
							A_2 = dictionary3;
							return true;
						}
					}
					IL_1CB9:
					if (A_0 == typeof(object))
					{
						A_2 = A_1;
						return true;
					}
					if (ReflectionTools.DoesTypeImplement(type, typeof(SerializedObject)))
					{
						if (!SerializedObject.rZxaCkcjtAUezTYzAYIIPqshypolA(A_0, A_1 as SerializedObject, out A_1, 511, null))
						{
							return false;
						}
						A_2 = A_1;
						return true;
					}
				}
				catch (Exception ex)
				{
					Debug.LogError(ex);
				}
				return false;
			}
		}

		// Token: 0x060031CB RID: 12747 RVA: 0x000BBE68 File Offset: 0x000BA068
		private static bool rZxaCkcjtAUezTYzAYIIPqshypolA(Type A_0, SerializedObject A_1, out object A_2, NumberStyles A_3 = 511, CultureInfo A_4 = null)
		{
			if (A_1 == null || A_0 == null)
			{
				A_2 = null;
				return false;
			}
			A_2 = Factory.CreateInstance(A_0, null);
			Dictionary<string, FieldInfo> dictionary;
			if (!SerializedObject.IBuhVbAuhvpTuvseLLErprgsPJTO.TryGetValue(A_0, ref dictionary))
			{
				dictionary = Enumerable.ToDictionary<FieldInfo, string>(Enumerable.Where<FieldInfo>(ReflectionTools.GetFields(A_0, ReflectionTools.BindingFlags.Instance | ReflectionTools.BindingFlags.Public | ReflectionTools.BindingFlags.NonPublic), new Func<FieldInfo, bool>(SerializedObject.qfSbrAkYihGeHkXnSxOlimAwNZYH.<>9.TqmwrRXDAIJDWHzTFVcSybOpanYD)), new Func<FieldInfo, string>(SerializedObject.qfSbrAkYihGeHkXnSxOlimAwNZYH.<>9.VPllEjXFePDxzWNTOZZnfjCDRNjI));
				SerializedObject.IBuhVbAuhvpTuvseLLErprgsPJTO.Add(A_0, dictionary);
			}
			Dictionary<string, PropertyInfo> dictionary2;
			if (!SerializedObject.istaxnJrRVRiCrGyHToLNPhnDnUW.TryGetValue(A_0, ref dictionary2))
			{
				dictionary2 = Enumerable.ToDictionary<PropertyInfo, string>(Enumerable.Where<PropertyInfo>(ReflectionTools.GetProperties(A_0, ReflectionTools.BindingFlags.Instance | ReflectionTools.BindingFlags.Public | ReflectionTools.BindingFlags.NonPublic), new Func<PropertyInfo, bool>(SerializedObject.qfSbrAkYihGeHkXnSxOlimAwNZYH.<>9.uBvEuaHLYVDDOjPLCprODlAfBPiHD)), new Func<PropertyInfo, string>(SerializedObject.qfSbrAkYihGeHkXnSxOlimAwNZYH.<>9.nJrKBTulKZlJHDyrooIMKGdSKLtK));
				SerializedObject.istaxnJrRVRiCrGyHToLNPhnDnUW.Add(A_0, dictionary2);
			}
			foreach (SerializedObject.Field field in A_1)
			{
				string name = field.name;
				object value = field.value;
				FieldInfo fieldInfo;
				object obj;
				PropertyInfo propertyInfo;
				if (dictionary.TryGetValue(name, ref fieldInfo))
				{
					if (SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw(fieldInfo.FieldType, value, out obj, A_3, A_4))
					{
						fieldInfo.SetValue(A_2, obj);
					}
				}
				else if (dictionary2.TryGetValue(name, ref propertyInfo) && propertyInfo.CanWrite && SerializedObject.CZVrFlxqWCnbtDsQBKVJjiTGwmcw(propertyInfo.PropertyType, value, out obj, A_3, A_4))
				{
					propertyInfo.SetValue(A_2, obj, null);
				}
			}
			ISerializationCallbackReceiver serializationCallbackReceiver = A_2 as ISerializationCallbackReceiver;
			if (serializationCallbackReceiver != null)
			{
				try
				{
					serializationCallbackReceiver.OnAfterDeserialize();
				}
				catch (Exception ex)
				{
					Logger.LogError(ex.ToString(), true);
				}
			}
			return true;
		}

		// Token: 0x060031CC RID: 12748 RVA: 0x000BC038 File Offset: 0x000BA238
		public static SerializedObject FromJson(Type type, string jsonString)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (string.IsNullOrEmpty(jsonString))
			{
				throw new ArgumentNullException("jsonString");
			}
			SerializedObject serializedObject = JsonParser.FromJson<SerializedObject>(jsonString, typeof(SerializedObject));
			if (serializedObject == null || serializedObject.count == 0)
			{
				throw new Exception("No data found in Json string.");
			}
			return serializedObject;
		}

		// Token: 0x060031CD RID: 12749 RVA: 0x000BC090 File Offset: 0x000BA290
		public static SerializedObject FromXml(Type type, string xmlString)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (string.IsNullOrEmpty(xmlString))
			{
				throw new ArgumentNullException("xmlString");
			}
			SerializedObject.wGOBTPlRmnISywNSgqFEnHyfWeos wGOBTPlRmnISywNSgqFEnHyfWeos = new SerializedObject.wGOBTPlRmnISywNSgqFEnHyfWeos(xmlString);
			if (!wGOBTPlRmnISywNSgqFEnHyfWeos.CgOpczmVymmvPenpeUfOYLGSEdJn)
			{
				throw new Exception("Failed to parse XML string.");
			}
			if (wGOBTPlRmnISywNSgqFEnHyfWeos.ZlrGyCZtHNUFBAApjEaomVdRGPtz.IEoUyfzoKDJYNBMbzQvTxwjVLjgV == 0)
			{
				throw new Exception("No data found in XML string.");
			}
			SerializedObject.wGOBTPlRmnISywNSgqFEnHyfWeos.EpUAMoFQjwMIKYoZhEhVdvllChneA epUAMoFQjwMIKYoZhEhVdvllChneA = wGOBTPlRmnISywNSgqFEnHyfWeos.ZlrGyCZtHNUFBAApjEaomVdRGPtz.LOuqpgDWeYdIfShqTFKAnkCkQrRN(type.Name);
			if (epUAMoFQjwMIKYoZhEhVdvllChneA == null)
			{
				throw new Exception("Main element not found in XML string.");
			}
			SerializedObject serializedObject = epUAMoFQjwMIKYoZhEhVdvllChneA.nwjBeUABpGyeOfGOZmenIaOhrHrrA() as SerializedObject;
			if (serializedObject == null || serializedObject.count == 0)
			{
				throw new Exception("No data found in XML string.");
			}
			return serializedObject;
		}

		// Token: 0x04001C8B RID: 7307
		private readonly IndexedDictionary<string, SerializedObject.VAmnvnpAZlroEFykwlsJMQxAOaBb> EahQXyedzxhKbwxjQNstuvcvWLcy;

		// Token: 0x04001C8C RID: 7308
		private SerializedObject.XmlInfo YAXukaCeKCGoeMILtrULyAMUzMud;

		// Token: 0x04001C8D RID: 7309
		private Type KWJUmYdExsQTcpzvZnuPzJrmqOsO;

		// Token: 0x04001C8E RID: 7310
		private SerializedObject.ObjectType HqPgRvXbRqUsDgSiWuRphqTbhTidA;

		// Token: 0x04001C8F RID: 7311
		private static readonly Dictionary<Type, Dictionary<string, FieldInfo>> IBuhVbAuhvpTuvseLLErprgsPJTO = new Dictionary<Type, Dictionary<string, FieldInfo>>();

		// Token: 0x04001C90 RID: 7312
		private static readonly Dictionary<Type, Dictionary<string, PropertyInfo>> istaxnJrRVRiCrGyHToLNPhnDnUW = new Dictionary<Type, Dictionary<string, PropertyInfo>>();

		// Token: 0x020004BD RID: 1213
		[CustomObfuscation(rename = false)]
		public enum ObjectType
		{
			// Token: 0x04001C92 RID: 7314
			[CustomObfuscation(rename = false)]
			Object,
			// Token: 0x04001C93 RID: 7315
			[CustomObfuscation(rename = false)]
			List
		}

		// Token: 0x020004BE RID: 1214
		[CustomObfuscation(rename = false)]
		[Flags]
		public enum FieldOptions
		{
			// Token: 0x04001C95 RID: 7317
			[CustomObfuscation(rename = false)]
			None = 0,
			// Token: 0x04001C96 RID: 7318
			[CustomObfuscation(rename = false)]
			ExculdeFromXml = 1
		}

		// Token: 0x020004BF RID: 1215
		private struct VAmnvnpAZlroEFykwlsJMQxAOaBb
		{
			// Token: 0x060031CF RID: 12751 RVA: 0x00034661 File Offset: 0x00032861
			public VAmnvnpAZlroEFykwlsJMQxAOaBb(Type A_1, object A_2, SerializedObject.FieldOptions A_3)
			{
				this.zFueuHJioSOfecYIjpSncEfZlVjs = A_1;
				this.tkanFLmeRPeexFzEtxjzudHDkIbNA = A_2;
				this.ltKmisjHGSaqieiwVwNEeKTQayG = A_3;
			}

			// Token: 0x060031D0 RID: 12752 RVA: 0x000BC130 File Offset: 0x000BA330
			public override string CFkORLyqqSbsltjGygjoOQMOMZnI()
			{
				return "" + "type = " + ((this.zFueuHJioSOfecYIjpSncEfZlVjs != null) ? this.zFueuHJioSOfecYIjpSncEfZlVjs.Name : "NULL") + "\n" + "value = " + ((this.tkanFLmeRPeexFzEtxjzudHDkIbNA != null) ? this.tkanFLmeRPeexFzEtxjzudHDkIbNA.ToString() : "NULL") + "\n" + "options = " + this.ltKmisjHGSaqieiwVwNEeKTQayG.ToString() + "\n";
			}

			// Token: 0x04001C97 RID: 7319
			public Type zFueuHJioSOfecYIjpSncEfZlVjs;

			// Token: 0x04001C98 RID: 7320
			public object tkanFLmeRPeexFzEtxjzudHDkIbNA;

			// Token: 0x04001C99 RID: 7321
			public SerializedObject.FieldOptions ltKmisjHGSaqieiwVwNEeKTQayG;
		}

		// Token: 0x020004C0 RID: 1216
		[CustomObfuscation(rename = false)]
		[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
		public struct Field
		{
			// Token: 0x060031D1 RID: 12753 RVA: 0x00034678 File Offset: 0x00032878
			public Field(string A_1, object A_2, Type A_3, SerializedObject.FieldOptions A_4)
			{
				this.name = A_1;
				this.value = A_2;
				this.type = A_3;
				this.options = A_4;
			}

			// Token: 0x060031D2 RID: 12754 RVA: 0x000BC1B4 File Offset: 0x000BA3B4
			public override string ToString()
			{
				return "name = " + ((this.name != null) ? this.name : "NULL") + "\n" + "value = " + ((this.value != null) ? this.value.ToString() : "NULL") + "\n" + "type = " + ((this.type != null) ? this.type.Name : "NULL") + "\n" + "options = " + this.options.ToString() + "\n";
			}

			// Token: 0x04001C9A RID: 7322
			public string name;

			// Token: 0x04001C9B RID: 7323
			public object value;

			// Token: 0x04001C9C RID: 7324
			public Type type;

			// Token: 0x04001C9D RID: 7325
			public SerializedObject.FieldOptions options;
		}

		// Token: 0x020004C1 RID: 1217
		[CustomObfuscation(rename = false)]
		[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
		public class XmlInfo
		{
			// Token: 0x17000AE7 RID: 2791
			// (get) Token: 0x060031D3 RID: 12755 RVA: 0x000BC258 File Offset: 0x000BA458
			public List<SerializedObject.XmlInfo.RUfcISggWVSXsmvtrTbxvdOpIJBK> attributes
			{
				get
				{
					List<SerializedObject.XmlInfo.RUfcISggWVSXsmvtrTbxvdOpIJBK> list;
					if ((list = this.oGTxuytQIVydPuhEvjtqDbZcVOlv) == null)
					{
						list = (this.oGTxuytQIVydPuhEvjtqDbZcVOlv = new List<SerializedObject.XmlInfo.RUfcISggWVSXsmvtrTbxvdOpIJBK>());
					}
					return list;
				}
			}

			// Token: 0x060031D5 RID: 12757 RVA: 0x000BC280 File Offset: 0x000BA480
			public override string ToString()
			{
				string text = "Attributes:\n";
				if (this.oGTxuytQIVydPuhEvjtqDbZcVOlv != null)
				{
					for (int i = 0; i < this.oGTxuytQIVydPuhEvjtqDbZcVOlv.Count; i++)
					{
						text = text + this.oGTxuytQIVydPuhEvjtqDbZcVOlv[i].ToString() + "\n";
					}
				}
				return text;
			}

			// Token: 0x04001C9E RID: 7326
			private List<SerializedObject.XmlInfo.RUfcISggWVSXsmvtrTbxvdOpIJBK> oGTxuytQIVydPuhEvjtqDbZcVOlv;

			// Token: 0x020004C2 RID: 1218
			public abstract class RUfcISggWVSXsmvtrTbxvdOpIJBK
			{
			}

			// Token: 0x020004C3 RID: 1219
			public class qVWOrqoFjiwaGGvztqCrYKekvqas : SerializedObject.XmlInfo.RUfcISggWVSXsmvtrTbxvdOpIJBK
			{
				// Token: 0x060031D7 RID: 12759 RVA: 0x000BC2D0 File Offset: 0x000BA4D0
				public override string CFkORLyqqSbsltjGygjoOQMOMZnI()
				{
					return "" + "prefix = " + this.jSQaoMdUbcZHdjuyEZNmSRNtEtrCb + "\n" + "localName = " + this.RIvUnhOoLgGRqvqnaPPwnhzDAlHn + "\n" + "ns = " + this.ShvZpgLDzWtPyvvsPCGDGlWtqlYc + "\n" + "value = " + this.tkanFLmeRPeexFzEtxjzudHDkIbNA + "\n";
				}

				// Token: 0x04001C9F RID: 7327
				public string jSQaoMdUbcZHdjuyEZNmSRNtEtrCb;

				// Token: 0x04001CA0 RID: 7328
				public string RIvUnhOoLgGRqvqnaPPwnhzDAlHn;

				// Token: 0x04001CA1 RID: 7329
				public string ShvZpgLDzWtPyvvsPCGDGlWtqlYc;

				// Token: 0x04001CA2 RID: 7330
				public string tkanFLmeRPeexFzEtxjzudHDkIbNA;
			}
		}

		// Token: 0x020004C4 RID: 1220
		[CustomObfuscation(rename = false)]
		[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
		public struct Enumerator : IDisposable, IEnumerator, IEnumerator<SerializedObject.Field>
		{
			// Token: 0x060031D9 RID: 12761 RVA: 0x0003469F File Offset: 0x0003289F
			internal Enumerator(object A_1)
			{
				this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp = (IndexedDictionary<string, SerializedObject.VAmnvnpAZlroEFykwlsJMQxAOaBb>)A_1;
				this.VRdhmsDTgHDxxhMhuNwmSoLJNySB = default(SerializedObject.Field);
				this.kGHAkiuiJOatxJCWhiusNQqIxecVA = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.GetEnumerator();
			}

			// Token: 0x060031DA RID: 12762 RVA: 0x000BC338 File Offset: 0x000BA538
			public bool MoveNext()
			{
				if (!this.kGHAkiuiJOatxJCWhiusNQqIxecVA.MoveNext())
				{
					return false;
				}
				KeyValuePair<string, SerializedObject.VAmnvnpAZlroEFykwlsJMQxAOaBb> keyValuePair = this.kGHAkiuiJOatxJCWhiusNQqIxecVA.Current;
				this.VRdhmsDTgHDxxhMhuNwmSoLJNySB = new SerializedObject.Field(keyValuePair.Key, keyValuePair.Value.tkanFLmeRPeexFzEtxjzudHDkIbNA, keyValuePair.Value.zFueuHJioSOfecYIjpSncEfZlVjs, keyValuePair.Value.ltKmisjHGSaqieiwVwNEeKTQayG);
				return true;
			}

			// Token: 0x17000AE8 RID: 2792
			// (get) Token: 0x060031DB RID: 12763 RVA: 0x000346CA File Offset: 0x000328CA
			public SerializedObject.Field Current
			{
				get
				{
					return this.VRdhmsDTgHDxxhMhuNwmSoLJNySB;
				}
			}

			// Token: 0x060031DC RID: 12764 RVA: 0x00011D31 File Offset: 0x0000FF31
			public void Dispose()
			{
			}

			// Token: 0x17000AE9 RID: 2793
			// (get) Token: 0x060031DD RID: 12765 RVA: 0x000346D2 File Offset: 0x000328D2
			object IEnumerator.Current
			{
				get
				{
					return this.VRdhmsDTgHDxxhMhuNwmSoLJNySB;
				}
			}

			// Token: 0x060031DE RID: 12766 RVA: 0x000346DF File Offset: 0x000328DF
			void IEnumerator.Reset()
			{
				this.VRdhmsDTgHDxxhMhuNwmSoLJNySB = default(SerializedObject.Field);
				this.kGHAkiuiJOatxJCWhiusNQqIxecVA = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.GetEnumerator();
			}

			// Token: 0x04001CA3 RID: 7331
			private IndexedDictionary<string, SerializedObject.VAmnvnpAZlroEFykwlsJMQxAOaBb> vDeLkTmsdUfQHwlDvBzJJtkqpiCp;

			// Token: 0x04001CA4 RID: 7332
			private SerializedObject.Field VRdhmsDTgHDxxhMhuNwmSoLJNySB;

			// Token: 0x04001CA5 RID: 7333
			private IEnumerator<KeyValuePair<string, SerializedObject.VAmnvnpAZlroEFykwlsJMQxAOaBb>> kGHAkiuiJOatxJCWhiusNQqIxecVA;
		}

		// Token: 0x020004C5 RID: 1221
		private class wGOBTPlRmnISywNSgqFEnHyfWeos
		{
			// Token: 0x17000AEA RID: 2794
			// (get) Token: 0x060031DF RID: 12767 RVA: 0x000346FE File Offset: 0x000328FE
			public SerializedObject.wGOBTPlRmnISywNSgqFEnHyfWeos.EpUAMoFQjwMIKYoZhEhVdvllChneA ZlrGyCZtHNUFBAApjEaomVdRGPtz
			{
				get
				{
					return this.jYeKChXvNpQARUlUXeyuVQdCOFmQ;
				}
			}

			// Token: 0x17000AEB RID: 2795
			// (get) Token: 0x060031E0 RID: 12768 RVA: 0x00034706 File Offset: 0x00032906
			public bool CgOpczmVymmvPenpeUfOYLGSEdJn
			{
				get
				{
					return this.jYeKChXvNpQARUlUXeyuVQdCOFmQ != null;
				}
			}

			// Token: 0x060031E1 RID: 12769 RVA: 0x000BC398 File Offset: 0x000BA598
			public wGOBTPlRmnISywNSgqFEnHyfWeos(string A_1)
			{
				if (string.IsNullOrEmpty(A_1))
				{
					throw new ArgumentNullException("xml");
				}
				try
				{
					using (StringReader stringReader = new StringReader(A_1))
					{
						XmlReader xmlReader = XmlReader.Create(stringReader);
						if (xmlReader == null)
						{
							throw new ArgumentNullException("reader");
						}
						this.jYeKChXvNpQARUlUXeyuVQdCOFmQ = new SerializedObject.wGOBTPlRmnISywNSgqFEnHyfWeos.EpUAMoFQjwMIKYoZhEhVdvllChneA("Root", null);
						this.newxOLXSFvjhTEwtwSezglPRhVPL(xmlReader);
					}
				}
				catch
				{
					this.jYeKChXvNpQARUlUXeyuVQdCOFmQ = null;
				}
			}

			// Token: 0x060031E2 RID: 12770 RVA: 0x000BC428 File Offset: 0x000BA628
			private void newxOLXSFvjhTEwtwSezglPRhVPL(XmlReader A_1)
			{
				SerializedObject.wGOBTPlRmnISywNSgqFEnHyfWeos.EpUAMoFQjwMIKYoZhEhVdvllChneA epUAMoFQjwMIKYoZhEhVdvllChneA = this.jYeKChXvNpQARUlUXeyuVQdCOFmQ;
				int num = 0;
				while (A_1.Read())
				{
					XmlNodeType nodeType = A_1.NodeType;
					if (nodeType == 8 || nodeType == 17)
					{
						num++;
					}
					else
					{
						bool flag = false;
						if (A_1.NodeType == 1)
						{
							if (A_1.IsStartElement())
							{
								bool isEmptyElement = A_1.IsEmptyElement;
								epUAMoFQjwMIKYoZhEhVdvllChneA = new SerializedObject.wGOBTPlRmnISywNSgqFEnHyfWeos.EpUAMoFQjwMIKYoZhEhVdvllChneA(A_1.LocalName, epUAMoFQjwMIKYoZhEhVdvllChneA);
								for (int i = 0; i < A_1.AttributeCount; i++)
								{
									A_1.MoveToNextAttribute();
									epUAMoFQjwMIKYoZhEhVdvllChneA.CyzkddOwoxQxQjeUpBoLIwbyUcOAA(A_1.Name, A_1.Value);
								}
								if (A_1.IsEmptyElement)
								{
									flag = true;
								}
							}
						}
						else if (A_1.NodeType == 3)
						{
							if (!A_1.IsEmptyElement && A_1.HasValue)
							{
								epUAMoFQjwMIKYoZhEhVdvllChneA.zcYOAbPBHFBLyjVJXwaDLMGYZiNr = A_1.ReadContentAsString();
							}
							else
							{
								flag = true;
							}
						}
						else
						{
							XmlNodeType nodeType2 = A_1.NodeType;
						}
						if ((flag || A_1.NodeType == 15) && epUAMoFQjwMIKYoZhEhVdvllChneA != null && epUAMoFQjwMIKYoZhEhVdvllChneA != this.jYeKChXvNpQARUlUXeyuVQdCOFmQ && A_1.Name == epUAMoFQjwMIKYoZhEhVdvllChneA.kqjEkJdaqxhmLXfgvhCDSpogjCLaA)
						{
							epUAMoFQjwMIKYoZhEhVdvllChneA = epUAMoFQjwMIKYoZhEhVdvllChneA.qaphobdakVIaivvjFduTdrrmNmbFb;
						}
						num++;
					}
				}
			}

			// Token: 0x060031E3 RID: 12771 RVA: 0x00034711 File Offset: 0x00032911
			public override string CFkORLyqqSbsltjGygjoOQMOMZnI()
			{
				if (this.jYeKChXvNpQARUlUXeyuVQdCOFmQ == null || this.jYeKChXvNpQARUlUXeyuVQdCOFmQ.IEoUyfzoKDJYNBMbzQvTxwjVLjgV == 0)
				{
					return "Document is empty.";
				}
				return this.jYeKChXvNpQARUlUXeyuVQdCOFmQ.ToString();
			}

			// Token: 0x04001CA6 RID: 7334
			private readonly SerializedObject.wGOBTPlRmnISywNSgqFEnHyfWeos.EpUAMoFQjwMIKYoZhEhVdvllChneA jYeKChXvNpQARUlUXeyuVQdCOFmQ;

			// Token: 0x020004C6 RID: 1222
			public class EpUAMoFQjwMIKYoZhEhVdvllChneA
			{
				// Token: 0x17000AEC RID: 2796
				// (get) Token: 0x060031E4 RID: 12772 RVA: 0x00034739 File Offset: 0x00032939
				public int IEoUyfzoKDJYNBMbzQvTxwjVLjgV
				{
					get
					{
						if (this.YWgSZlxyVTIMknPAeYwoWdQmWJyB == null)
						{
							return 0;
						}
						return this.YWgSZlxyVTIMknPAeYwoWdQmWJyB.Count;
					}
				}

				// Token: 0x17000AED RID: 2797
				// (get) Token: 0x060031E5 RID: 12773 RVA: 0x00034750 File Offset: 0x00032950
				public int XzoQkAmcKoBqyqkmpKpNNmWzgzwiA
				{
					get
					{
						if (this.BtWfIsEwOJedkXBMfyRrLmYvAHlFA == null)
						{
							return 0;
						}
						return this.BtWfIsEwOJedkXBMfyRrLmYvAHlFA.Count;
					}
				}

				// Token: 0x060031E6 RID: 12774 RVA: 0x00034767 File Offset: 0x00032967
				public EpUAMoFQjwMIKYoZhEhVdvllChneA(string A_1, SerializedObject.wGOBTPlRmnISywNSgqFEnHyfWeos.EpUAMoFQjwMIKYoZhEhVdvllChneA A_2)
				{
					this.kqjEkJdaqxhmLXfgvhCDSpogjCLaA = A_1;
					this.qaphobdakVIaivvjFduTdrrmNmbFb = A_2;
					if (A_2 != null)
					{
						A_2.SIKuCNoKFthOqRoJotssrAvxcexx(this);
					}
				}

				// Token: 0x060031E7 RID: 12775 RVA: 0x00034787 File Offset: 0x00032987
				public void SIKuCNoKFthOqRoJotssrAvxcexx(SerializedObject.wGOBTPlRmnISywNSgqFEnHyfWeos.EpUAMoFQjwMIKYoZhEhVdvllChneA A_1)
				{
					if (A_1 == null)
					{
						return;
					}
					if (this.YWgSZlxyVTIMknPAeYwoWdQmWJyB == null)
					{
						this.YWgSZlxyVTIMknPAeYwoWdQmWJyB = new List<SerializedObject.wGOBTPlRmnISywNSgqFEnHyfWeos.EpUAMoFQjwMIKYoZhEhVdvllChneA>();
					}
					this.YWgSZlxyVTIMknPAeYwoWdQmWJyB.Add(A_1);
				}

				// Token: 0x060031E8 RID: 12776 RVA: 0x000BC538 File Offset: 0x000BA738
				public void CyzkddOwoxQxQjeUpBoLIwbyUcOAA(string A_1, string A_2)
				{
					if (string.IsNullOrEmpty(A_1))
					{
						return;
					}
					if (this.BtWfIsEwOJedkXBMfyRrLmYvAHlFA == null)
					{
						this.BtWfIsEwOJedkXBMfyRrLmYvAHlFA = new Dictionary<string, string>();
					}
					if (this.BtWfIsEwOJedkXBMfyRrLmYvAHlFA.ContainsKey(A_1))
					{
						this.BtWfIsEwOJedkXBMfyRrLmYvAHlFA[A_1] = A_2;
						return;
					}
					this.BtWfIsEwOJedkXBMfyRrLmYvAHlFA.Add(A_1, A_2);
				}

				// Token: 0x060031E9 RID: 12777 RVA: 0x000347AC File Offset: 0x000329AC
				public bool dPLbHggTFrrHeKPSQdPGWFVkrDCjA(string A_1)
				{
					return this.LOuqpgDWeYdIfShqTFKAnkCkQrRN(A_1) != null;
				}

				// Token: 0x060031EA RID: 12778 RVA: 0x000BC58C File Offset: 0x000BA78C
				public SerializedObject.wGOBTPlRmnISywNSgqFEnHyfWeos.EpUAMoFQjwMIKYoZhEhVdvllChneA LOuqpgDWeYdIfShqTFKAnkCkQrRN(string A_1)
				{
					if (this.IEoUyfzoKDJYNBMbzQvTxwjVLjgV == 0)
					{
						return null;
					}
					for (int i = 0; i < this.YWgSZlxyVTIMknPAeYwoWdQmWJyB.Count; i++)
					{
						if (string.Equals(this.YWgSZlxyVTIMknPAeYwoWdQmWJyB[i].kqjEkJdaqxhmLXfgvhCDSpogjCLaA, A_1, 4))
						{
							return this.YWgSZlxyVTIMknPAeYwoWdQmWJyB[i];
						}
					}
					return null;
				}

				// Token: 0x060031EB RID: 12779 RVA: 0x000BC5E4 File Offset: 0x000BA7E4
				public object nwjBeUABpGyeOfGOZmenIaOhrHrrA()
				{
					if (this.IEoUyfzoKDJYNBMbzQvTxwjVLjgV == 0)
					{
						return this.zcYOAbPBHFBLyjVJXwaDLMGYZiNr;
					}
					SerializedObject serializedObject = new SerializedObject(null, SerializedObject.ObjectType.List);
					for (int i = 0; i < this.IEoUyfzoKDJYNBMbzQvTxwjVLjgV; i++)
					{
						SerializedObject.wGOBTPlRmnISywNSgqFEnHyfWeos.EpUAMoFQjwMIKYoZhEhVdvllChneA epUAMoFQjwMIKYoZhEhVdvllChneA = this.YWgSZlxyVTIMknPAeYwoWdQmWJyB[i];
						if (epUAMoFQjwMIKYoZhEhVdvllChneA != null)
						{
							serializedObject.Add(epUAMoFQjwMIKYoZhEhVdvllChneA.kqjEkJdaqxhmLXfgvhCDSpogjCLaA, epUAMoFQjwMIKYoZhEhVdvllChneA.nwjBeUABpGyeOfGOZmenIaOhrHrrA());
						}
					}
					return serializedObject;
				}

				// Token: 0x060031EC RID: 12780 RVA: 0x000347B8 File Offset: 0x000329B8
				public override string CFkORLyqqSbsltjGygjoOQMOMZnI()
				{
					return this.CFkORLyqqSbsltjGygjoOQMOMZnI("", 0);
				}

				// Token: 0x060031ED RID: 12781 RVA: 0x000BC63C File Offset: 0x000BA83C
				private string CFkORLyqqSbsltjGygjoOQMOMZnI(string A_1, int A_2)
				{
					string text = "";
					for (int i = 0; i < A_2; i++)
					{
						text += "    ";
					}
					A_1 = string.Concat(new string[] { A_1, text, "Name = ", this.kqjEkJdaqxhmLXfgvhCDSpogjCLaA, "\n" });
					A_1 = string.Concat(new string[]
					{
						A_1,
						text,
						"Content = ",
						(this.zcYOAbPBHFBLyjVJXwaDLMGYZiNr == null) ? "NULL" : this.zcYOAbPBHFBLyjVJXwaDLMGYZiNr.ToString(),
						"\n"
					});
					A_1 = string.Concat(new string[]
					{
						A_1,
						text,
						"Attribute Count = ",
						this.XzoQkAmcKoBqyqkmpKpNNmWzgzwiA.ToString(),
						"\n"
					});
					if (this.BtWfIsEwOJedkXBMfyRrLmYvAHlFA != null)
					{
						foreach (KeyValuePair<string, string> keyValuePair in this.BtWfIsEwOJedkXBMfyRrLmYvAHlFA)
						{
							A_1 = string.Concat(new string[] { A_1, text, "Attribute ", keyValuePair.Key, ": = ", keyValuePair.Value, "\n" });
						}
					}
					A_1 = string.Concat(new string[]
					{
						A_1,
						text,
						"Child Count = ",
						this.IEoUyfzoKDJYNBMbzQvTxwjVLjgV.ToString(),
						"\n"
					});
					if (this.YWgSZlxyVTIMknPAeYwoWdQmWJyB != null)
					{
						string text2 = "";
						foreach (SerializedObject.wGOBTPlRmnISywNSgqFEnHyfWeos.EpUAMoFQjwMIKYoZhEhVdvllChneA epUAMoFQjwMIKYoZhEhVdvllChneA in this.YWgSZlxyVTIMknPAeYwoWdQmWJyB)
						{
							text2 += "\n";
							text2 = epUAMoFQjwMIKYoZhEhVdvllChneA.CFkORLyqqSbsltjGygjoOQMOMZnI(text2, A_2 + 1);
						}
						A_1 += text2;
					}
					return A_1;
				}

				// Token: 0x04001CA7 RID: 7335
				public readonly string kqjEkJdaqxhmLXfgvhCDSpogjCLaA;

				// Token: 0x04001CA8 RID: 7336
				public readonly SerializedObject.wGOBTPlRmnISywNSgqFEnHyfWeos.EpUAMoFQjwMIKYoZhEhVdvllChneA qaphobdakVIaivvjFduTdrrmNmbFb;

				// Token: 0x04001CA9 RID: 7337
				public string zcYOAbPBHFBLyjVJXwaDLMGYZiNr;

				// Token: 0x04001CAA RID: 7338
				public Dictionary<string, string> BtWfIsEwOJedkXBMfyRrLmYvAHlFA;

				// Token: 0x04001CAB RID: 7339
				public List<SerializedObject.wGOBTPlRmnISywNSgqFEnHyfWeos.EpUAMoFQjwMIKYoZhEhVdvllChneA> YWgSZlxyVTIMknPAeYwoWdQmWJyB;
			}
		}

		// Token: 0x020004C7 RID: 1223
		[CompilerGenerated]
		[Serializable]
		private sealed class qfSbrAkYihGeHkXnSxOlimAwNZYH
		{
			// Token: 0x060031F0 RID: 12784 RVA: 0x000B37FC File Offset: 0x000B19FC
			internal bool TqmwrRXDAIJDWHzTFVcSybOpanYD(FieldInfo A_1)
			{
				return (A_1.IsPublic || A_1.IsDefined(typeof(SerializeAttribute), true) || A_1.IsDefined(typeof(SerializeField), true)) && !A_1.IsDefined(typeof(NonSerializedAttribute), true) && !A_1.IsDefined(typeof(DoNotSerializeAttribute), true);
			}

			// Token: 0x060031F1 RID: 12785 RVA: 0x000B3860 File Offset: 0x000B1A60
			internal string VPllEjXFePDxzWNTOZZnfjCDRNjI(FieldInfo A_1)
			{
				string name;
				if (A_1.IsDefined(typeof(SerializeAttribute), true) && !string.IsNullOrEmpty(name = (CollectionTools.GetValue<object>(A_1.GetCustomAttributes(typeof(SerializeAttribute), true), 0) as SerializeAttribute).Name))
				{
					return name;
				}
				return A_1.Name;
			}

			// Token: 0x060031F2 RID: 12786 RVA: 0x00031C80 File Offset: 0x0002FE80
			internal bool uBvEuaHLYVDDOjPLCprODlAfBPiHD(PropertyInfo A_1)
			{
				return A_1.CanWrite && A_1.IsDefined(typeof(SerializeAttribute), true) && !A_1.IsDefined(typeof(DoNotSerializeAttribute), true);
			}

			// Token: 0x060031F3 RID: 12787 RVA: 0x000B3860 File Offset: 0x000B1A60
			internal string nJrKBTulKZlJHDyrooIMKGdSKLtK(PropertyInfo A_1)
			{
				string name;
				if (A_1.IsDefined(typeof(SerializeAttribute), true) && !string.IsNullOrEmpty(name = (CollectionTools.GetValue<object>(A_1.GetCustomAttributes(typeof(SerializeAttribute), true), 0) as SerializeAttribute).Name))
				{
					return name;
				}
				return A_1.Name;
			}

			// Token: 0x04001CAC RID: 7340
			public static readonly SerializedObject.qfSbrAkYihGeHkXnSxOlimAwNZYH <>9 = new SerializedObject.qfSbrAkYihGeHkXnSxOlimAwNZYH();

			// Token: 0x04001CAD RID: 7341
			public static Func<FieldInfo, bool> <>9__63_0;

			// Token: 0x04001CAE RID: 7342
			public static Func<FieldInfo, string> <>9__63_1;

			// Token: 0x04001CAF RID: 7343
			public static Func<PropertyInfo, bool> <>9__63_2;

			// Token: 0x04001CB0 RID: 7344
			public static Func<PropertyInfo, string> <>9__63_3;
		}
	}
}
