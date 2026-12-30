using CreativeMinds.CQSLight.Abstract;
using CreativeMinds.CQSLight.Authorisation;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace CreativeMinds.CQSLight.AspNetCore {

	public abstract class BaseAspNetCoreAuthoriser<TMessage> : IAuthoriser<TMessage> where TMessage : IMessage {
		protected readonly IHttpContextAccessor httpContextAccessor;

		protected BaseAspNetCoreAuthoriser(IHttpContextAccessor httpContextAccessor) {
			this.httpContextAccessor = httpContextAccessor ?? throw new System.ArgumentNullException(nameof(httpContextAccessor));
		}

		public async Task<AuthorisationResult> AuthoriseAsync(TMessage message, CancellationToken cancellationToken) {
			if (this.httpContextAccessor.HttpContext.User?.Identity?.IsAuthenticated == true) {
				return await this.AuthoriseAsync(this.httpContextAccessor.HttpContext.User, message, cancellationToken);
			}

			AuthorisationResult result = new AuthorisationResult();

			result.AddFailure(nameof(this.httpContextAccessor.HttpContext.User), -2);

			return result;
		}

		protected abstract Task<AuthorisationResult> AuthoriseAsync(ClaimsPrincipal user, TMessage message, CancellationToken cancellationToken);
	}
}
