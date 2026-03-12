using Domain;
using System;
using System.Collections.Generic;
using System.Text;
using Domain.Interfaces;

namespace Application.Services
{
    public class UriComposer: IUriComposer
    {
        private readonly CatalogSettings _catalogSettings;

        public UriComposer(CatalogSettings catalogSettings) => _catalogSettings = catalogSettings;

        public string ComposePicUri(string uriTemplate)
        {
            // Nếu uriTemplate đã là một URI tuyệt đối, trả về nó như cũ
            return uriTemplate.Replace("", _catalogSettings.CatalogBaseUrl);
        }
    }
}
