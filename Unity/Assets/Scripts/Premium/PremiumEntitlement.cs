using System; using UnityEngine;
namespace Strikora.Premium {
 [Serializable] public class PremiumEntitlement { public string productId,transactionId,platform; public long expiresAtUnix; public bool isLifetime; public bool IsActive(long now)=>isLifetime||(expiresAtUnix>now&&!string.IsNullOrEmpty(transactionId)); }
 public interface IStoreReceiptVerifier { void Verify(string platform,string productId,string receipt,Action<bool,PremiumEntitlement,string> completed); }
 public class PremiumAccess:MonoBehaviour { [SerializeField] string requiredProductId="strikora.premium"; PremiumEntitlement entitlement;
 public bool HasPremium=>entitlement!=null&&entitlement.productId==requiredProductId&&entitlement.IsActive(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
 // Apply only after trusted server-side store receipt verification.
 public void ApplyVerifiedEntitlement(PremiumEntitlement verified){if(verified!=null&&verified.productId==requiredProductId)entitlement=verified;}
 } }