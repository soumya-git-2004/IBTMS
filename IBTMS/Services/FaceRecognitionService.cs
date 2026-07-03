using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using Emgu.CV;
using Emgu.CV.Face;
using Emgu.CV.Util;
using Emgu.CV.Structure;
using IBTMS.Data;

namespace IBTMS.Services
{
    public static class FaceRecognitionService
    {
        private static LBPHFaceRecognizer? _recognizer;
        private static readonly Dictionary<int, string> _labelToUserMap = new();
        private static readonly CascadeClassifier _faceDetector;
        private static readonly string CascadePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "haarcascade_frontalface_default.xml");

        static FaceRecognitionService()
        {
            string projectCascadePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "haarcascade_frontalface_default.xml");
            
            if (File.Exists(CascadePath))
            {
                _faceDetector = new CascadeClassifier(CascadePath);
            }
            else if (File.Exists(projectCascadePath))
            {
                _faceDetector = new CascadeClassifier(projectCascadePath);
            }
            else
            {
                string relativePath = Path.Combine(Directory.GetCurrentDirectory(), "haarcascade_frontalface_default.xml");
                if (File.Exists(relativePath))
                {
                    _faceDetector = new CascadeClassifier(relativePath);
                }
                else
                {
                    _faceDetector = new CascadeClassifier();
                }
            }
        }

        public static bool IsDetectorLoaded => _faceDetector != null && _faceDetector.Ptr != IntPtr.Zero;

        public static CascadeClassifier FaceDetector => _faceDetector;

        public static bool Train()
        {
            try
            {
                _labelToUserMap.Clear();
                
                if (!DatabaseService.DatabaseExists) return false;

                string sql = "SELECT Username, [FaceImagePath] FROM UserTable WHERE [FaceImagePath] IS NOT NULL AND [FaceImagePath] <> ''";
                DataTable dt = DatabaseService.ExecuteQuery(sql);
                if (dt.Rows.Count == 0) return false;

                using VectorOfMat images = new();
                using VectorOfInt labels = new();
                
                int currentLabel = 1;

                foreach (DataRow row in dt.Rows)
                {
                    string username = row["Username"]?.ToString() ?? string.Empty;
                    string imgPath = row["FaceImagePath"]?.ToString() ?? string.Empty;

                    if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(imgPath))
                    {
                        continue;
                    }

                    if (!Path.IsPathRooted(imgPath))
                    {
                        string localCombined = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imgPath);
                        if (File.Exists(localCombined))
                        {
                            imgPath = localCombined;
                        }
                    }

                    if (!File.Exists(imgPath))
                    {
                        string fileName = Path.GetFileName(imgPath);
                        string localPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CapturedFaces", fileName);
                        if (File.Exists(localPath))
                        {
                            imgPath = localPath;
                        }
                        else
                        {
                            string projectFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "CapturedFaces", fileName);
                            if (File.Exists(projectFolderPath))
                            {
                                imgPath = Path.GetFullPath(projectFolderPath);
                            }
                            else
                            {
                                continue;
                            }
                        }
                    }

                    using Mat faceMat = CvInvoke.Imread(imgPath, Emgu.CV.CvEnum.ImreadModes.Grayscale);
                    if (faceMat.IsEmpty) continue;

                    Mat resizedMat = new();
                    CvInvoke.Resize(faceMat, resizedMat, new Size(200, 200));

                    images.Push(resizedMat);
                    labels.Push(new[] { currentLabel });

                    _labelToUserMap[currentLabel] = username;
                    currentLabel++;
                }

                if (images.Size > 0)
                {
                    _recognizer = new LBPHFaceRecognizer(1, 8, 8, 8, 100.0);
                    _recognizer.Train(images, labels);
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error training face recognizer: " + ex.ToString());
            }

            return false;
        }

        public static string Predict(Mat grayFaceFrame, out double confidence)
        {
            confidence = double.MaxValue;
            if (_recognizer == null)
            {
                if (!Train()) return string.Empty;
            }

            if (_recognizer == null) return string.Empty;

            try
            {
                using Mat resizedFace = new();
                CvInvoke.Resize(grayFaceFrame, resizedFace, new Size(200, 200));

                var prediction = _recognizer.Predict(resizedFace);
                if (prediction.Label != -1 && _labelToUserMap.TryGetValue(prediction.Label, out string? username))
                {
                    confidence = prediction.Distance;
                    return username;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Prediction error: " + ex.ToString());
            }

            return string.Empty;
        }

        public static Rectangle[] DetectFaces(Mat frame)
        {
            if (!IsDetectorLoaded) return Array.Empty<Rectangle>();

            try
            {
                using Mat grayFrame = new();
                if (frame.NumberOfChannels > 1)
                {
                    CvInvoke.CvtColor(frame, grayFrame, Emgu.CV.CvEnum.ColorConversion.Bgr2Gray);
                }
                else
                {
                    frame.CopyTo(grayFrame);
                }

                CvInvoke.EqualizeHist(grayFrame, grayFrame);

                return _faceDetector.DetectMultiScale(
                    grayFrame,
                    1.1,
                    3,
                    new Size(30, 30));
            }
            catch
            {
                return Array.Empty<Rectangle>();
            }
        }
    }
}
