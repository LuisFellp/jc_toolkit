#pragma once

#include <stdio.h>
#include <string.h>
#include <string>
#include <vector>

#pragma managed(push, off)

// Minimal animated GIF writer for 8-bit intensity frames. It keeps 64 levels, which a
// sensor this noisy does not miss, and which makes the files several times smaller.
class gif_writer {
public:
    gif_writer(const std::wstring &path, int width, int height, const unsigned int palette[256])
        : file_(nullptr), width_(width), height_(height), ok_(false) {
        if (_wfopen_s(&file_, path.c_str(), L"wb") != 0 || !file_)
            return;
        ok_ = true;
        write("GIF89a", 6);
        put16(width);
        put16(height);
        const unsigned char screen[3] = { 0xF5, 0, 0 }; // Global table with 64 colors
        write(screen, 3);
        for (int i = 0; i < 64; i++) {
            unsigned int color = palette[i * 255 / 63];
            const unsigned char rgb[3] = { (unsigned char)(color >> 16), (unsigned char)(color >> 8), (unsigned char)color };
            write(rgb, 3);
        }
        write("\x21\xFF\x0BNETSCAPE2.0\x03\x01\x00\x00\x00", 19); // Loop forever
    }

    void add_frame(const std::vector<unsigned char> &pixels, int delay_cs) {
        const unsigned char control[4] = { 0x21, 0xF9, 4, 0 };
        write(control, 4);
        put16(delay_cs);
        const unsigned char control_end[3] = { 0, 0, 0x2C };
        write(control_end, 3);
        put16(0);
        put16(0);
        put16(width_);
        put16(height_);
        const unsigned char image[2] = { 0, 6 };
        write(image, 2);
        compress(pixels);
        for (size_t pos = 0; pos < data_.size(); pos += 255) {
            unsigned char size = (unsigned char)(data_.size() - pos < 255 ? data_.size() - pos : 255);
            write(&size, 1);
            write(&data_[pos], size);
        }
        write("", 1);
    }

    bool finish() {
        if (!file_)
            return false;
        write(";", 1);
        if (fclose(file_) != 0)
            ok_ = false;
        file_ = nullptr;
        return ok_;
    }

    ~gif_writer() {
        if (file_)
            fclose(file_);
    }

private:
    gif_writer(const gif_writer &);
    gif_writer &operator=(const gif_writer &);

    void write(const void *data, size_t size) {
        if (file_ && fwrite(data, 1, size, file_) != size)
            ok_ = false;
    }

    void put16(int value) {
        const unsigned char bytes[2] = { (unsigned char)value, (unsigned char)(value >> 8) };
        write(bytes, 2);
    }

    void emit(int code, int bits) {
        bit_buffer_ |= (unsigned int)code << bit_count_;
        bit_count_ += bits;
        while (bit_count_ >= 8) {
            data_.push_back((unsigned char)bit_buffer_);
            bit_buffer_ >>= 8;
            bit_count_ -= 8;
        }
    }

    void compress(const std::vector<unsigned char> &pixels) {
        const int clear = 64, end = 65;
        data_.clear();
        bit_buffer_ = 0;
        bit_count_ = 0;
        next_.assign(4096 * 64, 0);
        int next_code = end + 1, bits = 7;
        emit(clear, bits);
        int current = pixels[0] >> 2;
        for (size_t i = 1; i < pixels.size(); i++) {
            int value = pixels[i] >> 2;
            unsigned short &child = next_[current * 64 + value];
            if (child) {
                current = child;
                continue;
            }
            emit(current, bits);
            if (next_code < 4096) {
                if (next_code == 1 << bits)
                    bits++;
                child = (unsigned short)next_code++;
            }
            else {
                emit(clear, bits);
                next_.assign(4096 * 64, 0);
                next_code = end + 1;
                bits = 7;
            }
            current = value;
        }
        emit(current, bits);
        // The decoder adds one more entry after that code, which may widen the next one.
        if (next_code == 1 << bits && bits < 12)
            bits++;
        emit(end, bits);
        if (bit_count_ > 0)
            emit(0, 8 - bit_count_);
    }

    FILE *file_;
    int width_, height_;
    bool ok_;
    unsigned int bit_buffer_;
    int bit_count_;
    std::vector<unsigned char> data_;
    std::vector<unsigned short> next_;
};

// Turns a sensor frame upright, as shown on screen, and smooths it while resizing.
inline std::vector<unsigned char> upright_frame(const std::vector<unsigned char> &source, int source_width,
    int source_height, int width, int height) {
    std::vector<unsigned char> result(width * height);
    for (int y = 0; y < height; y++) {
        float column = (y + 0.5f) * source_width / height - 0.5f;
        if (column < 0) column = 0;
        int c0 = (int)column, c1 = c0 + 1 < source_width ? c0 + 1 : c0;
        float fc = column - c0;
        for (int x = 0; x < width; x++) {
            float row = source_height - 1 - ((x + 0.5f) * source_height / width - 0.5f);
            if (row < 0) row = 0;
            if (row > source_height - 1) row = (float)(source_height - 1);
            int r0 = (int)row, r1 = r0 + 1 < source_height ? r0 + 1 : r0;
            float fr = row - r0;
            float top = source[r0 * source_width + c0] * (1 - fc) + source[r0 * source_width + c1] * fc;
            float bottom = source[r1 * source_width + c0] * (1 - fc) + source[r1 * source_width + c1] * fc;
            result[y * width + x] = (unsigned char)(top * (1 - fr) + bottom * fr + 0.5f);
        }
    }
    return result;
}

#pragma managed(pop)
