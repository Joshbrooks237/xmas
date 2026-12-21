using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SnowGlobe
{
    /// <summary>
    /// Applies presentation defaults for the snow globe: fog, ambient light, and camera post-processing.
    /// </summary>
    public class SnowGlobePresentation : MonoBehaviour
    {
        [SerializeField] Color fogColor = new Color(0.58f, 0.68f, 0.80f, 1f);
        [SerializeField] float fogDensity = 0.010f;
        [SerializeField] Color ambientSky = new Color(0.62f, 0.70f, 0.84f);
        [SerializeField] Color ambientEquator = new Color(0.52f, 0.50f, 0.48f);
        [SerializeField] Color ambientGround = new Color(0.28f, 0.26f, 0.24f);

        void Awake()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogDensity = fogDensity;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = ambientSky;
            RenderSettings.ambientEquatorColor = ambientEquator;
            RenderSettings.ambientGroundColor = ambientGround;
            RenderSettings.reflectionIntensity = 0.68f;

            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.025f, 0.03f, 0.045f, 1f);
                cam.allowHDR = true;
                var extra = cam.GetUniversalAdditionalCameraData();
                extra.renderPostProcessing = true;
                extra.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            }
        }
    }
}
