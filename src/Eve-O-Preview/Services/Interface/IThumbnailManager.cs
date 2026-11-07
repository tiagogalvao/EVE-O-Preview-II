using System;
using System.Collections.Generic;
using System.Drawing;

namespace EveOPreview.Services.Interface
{
    public interface IThumbnailManager
    {
        event Action<IReadOnlyList<string>, IReadOnlyList<string>> ThumbnailListUpdated;
        event Action<Size> ThumbnailActiveSizeUpdated;

        void Start();
        void Stop();
        void UpdateThumbnailsSize();
        void UpdateThumbnailFrames();
    }
}
