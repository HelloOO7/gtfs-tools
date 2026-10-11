using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace CzpttModel
{
    /// <summary>
    /// Informace o výchozí a cílové stanici vlaku, jsou-li mimo trasu IM (v našem případě SŽ).
    /// Často je vyplněno i pro vnitrostátní trasy, v takovém případě jsou údaje nadbytečné.
    /// </summary>
    [XmlRoot]
    public class CZPTTHeader
    {
        /// <summary>
        /// Identifikace výchozího bodu trasy vlaku, s ohledem na mezinárodní přesahy.
        /// </summary>
        [XmlElement]
        public LocationIdent CZForeignOriginLocation { get; set; }
        /// <summary>
        /// Identifikace cílového bodu trasy vlaku, s ohledem na mezinárodní přesahy.
        /// </summary>
        [XmlElement]
        public LocationIdent CZForeignDestinationLocation { get; set; }
    }
}
