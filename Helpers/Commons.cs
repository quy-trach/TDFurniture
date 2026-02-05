namespace TDFurniture.Helpers
{
    public static class Commons
    {
        // Bảng ánh xạ ký tự có dấu sang không dấu
        private static readonly string[] VietnameseSigns = new[]
        {
            "aáàảãạăắằẳẵặâấầẩẫậ", "AÁÀẢÃẠĂẮẰẲẴẶÂẤẦẨẪẬ",
            "dđ", "DĐ",
            "eéèẻẽẹêếềểễệ", "EÉÈẺẼẸÊẾỀỂỄỆ",
            "iíìỉĩị", "IÍÌỈĨỊ",
            "oóòỏõọôốồổỗộơớờởỡợ", "OÓÒỎÕỌÔỐỒỔỖỘƠỚỜỞỠỢ",
            "uúùủũụưứừửữự", "UÚÙỦŨỤƯỨỪỬỮỰ",
            "yýỳỷỹỵ", "YÝỲỶỸỴ"
        };

        /// <summary>
        /// Chuyển chuỗi có dấu tiếng Việt thành chuỗi không dấu
        /// </summary>
        public static string ToNoSign(this string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            var result = value.ToCharArray();

            for (int i = 0; i < result.Length; i++)
            {
                for (int j = 0; j < VietnameseSigns.Length; j += 2)
                {
                    if (VietnameseSigns[j].Contains(result[i]))
                    {
                        result[i] = VietnameseSigns[j][0]; // Lấy ký tự không dấu đầu tiên
                        break;
                    }
                }
            }

            return new string(result);
        }

        /// <summary>
        /// Chuyển chuỗi thành dạng thân thiện với URL (slug)
        /// Ví dụ: "Hôm nay là một ngày đẹp trời!" → "hom-nay-la-mot-ngay-dep-troi"
        /// </summary>
        public static string ToUrlFormat(this string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            // Bước 1: Chuyển không dấu
            string noSign = ToNoSign(value);

            // Bước 2: Chuyển thành chữ thường
            noSign = noSign.ToLowerInvariant();

            // Bước 3: Thay các ký tự không phải chữ/số bằng dấu cách
            string cleaned = "";
            foreach (char c in noSign)
            {
                if (char.IsLetterOrDigit(c) || c == ' ')
                {
                    cleaned += c;
                }
                else
                {
                    cleaned += " "; // thay các ký tự đặc biệt bằng khoảng trắng
                }
            }

            // Bước 4: Chuẩn hóa khoảng trắng (nhiều khoảng trắng thành 1)
            // Bước 5: Thay khoảng trắng bằng dấu gạch ngang
            string slug = string.Join("-",
                cleaned.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));

            // Bước 6: Loại bỏ dấu gạch ngang ở đầu và cuối (nếu có)
            return slug.Trim('-');
        }

        /// <summary>
        /// Chuyển 1 chuỗi chứa danh sách url ảnh thành 1 mảng các url ảnh.
        /// </summary>
        /// <param name="value">Chuỗi chứa danh sách url ảnh. Phân cách bằng dấu \n.</param>
        /// <returns>Trả về 1 mảng các url ảnh.</returns>
        public static string[] ToImageArray(this string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Array.Empty<string>();
            }

            return value
                .Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(url => url.Trim())
                .Where(url => !string.IsNullOrWhiteSpace(url))
                .ToArray();
        }

    }
}