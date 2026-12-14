#pragma once
// Key/value store abstraction. Phase 1 ships the INI implementation; the SQLite
// implementation drops in behind the same interface once the amalgamation is
// vendored (see DECISIONS.md D-07). Never throws.
#include <map>
#include <mutex>
#include <string>
#include <vector>

#include "sx/result.hpp"

namespace sx {

class IStore {
public:
    virtual ~IStore() = default;
    virtual Result<std::string> Get(std::string_view section, std::string_view key) const = 0;
    virtual bool Has(std::string_view section, std::string_view key) const = 0;
    virtual void Set(std::string_view section, std::string_view key, std::string_view value) = 0;
    virtual void Remove(std::string_view section, std::string_view key) = 0;
    virtual std::vector<std::string> Keys(std::string_view section) const = 0;
    virtual Status Save() const = 0;
};

class IniStore final : public IStore {
public:
    IniStore() = default;
    IniStore(IniStore&& other) noexcept { *this = std::move(other); }
    IniStore& operator=(IniStore&& other) noexcept {
        std::lock_guard lock(other.mutex_);
        path_ = std::move(other.path_);
        sections_ = std::move(other.sections_);
        return *this;
    }

    static Result<IniStore> Load(const std::wstring& path);

    Result<std::string> Get(std::string_view section, std::string_view key) const override;
    bool Has(std::string_view section, std::string_view key) const override;
    void Set(std::string_view section, std::string_view key, std::string_view value) override;
    void Remove(std::string_view section, std::string_view key) override;
    std::vector<std::string> Keys(std::string_view section) const override;
    Status Save() const override;

private:
    mutable std::mutex mutex_;
    std::wstring path_;
    std::map<std::string, std::map<std::string, std::string>> sections_;
};

}  // namespace sx
