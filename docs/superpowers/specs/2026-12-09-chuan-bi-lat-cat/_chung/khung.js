/*
 * Dựng sidebar điều hướng và mục lục trong trang từ window.TAI_LIEU (muc-luc.js).
 * Hoạt động thuần DOM khi mở trực tiếp qua file://.
 */
(function () {
  var data = window.TAI_LIEU;
  var aside = document.querySelector('[data-khung-ben]');
  var main = document.querySelector('[data-khung-noi-dung]');
  if (!data || !aside || !main) return;

  var tepHienTai = (window.location.pathname.split('/').pop() || 'index.html').toLowerCase();
  if (tepHienTai === '') tepHienTai = 'index.html';

  aside.innerHTML = '';

  var veTrangChu = document.createElement('a');
  veTrangChu.className = 'ben__ten';
  veTrangChu.href = 'index.html';
  veTrangChu.textContent = '← Tổng quan Spec';
  aside.appendChild(veTrangChu);

  var tieuDe = document.createElement('div');
  tieuDe.className = 'ben__tieu-de';
  tieuDe.textContent = data.ten || 'Tài liệu Spec';
  aside.appendChild(tieuDe);

  if (data.phu) {
    var phu = document.createElement('p');
    phu.className = 'ben__phu';
    phu.textContent = data.phu;
    aside.appendChild(phu);
  }

  var dsHienTai = null;
  var cacTrang = [];

  function damBaoDanhSach() {
    if (!dsHienTai) {
      dsHienTai = document.createElement('ul');
      dsHienTai.className = 'ben__ds';
      aside.appendChild(dsHienTai);
    }
    return dsHienTai;
  }

  (data.trang || []).forEach(function (muc) {
    if (muc.nhom) {
      var nhomEl = document.createElement('div');
      nhomEl.className = 'ben__nhom';
      nhomEl.textContent = muc.nhom;
      aside.appendChild(nhomEl);
      dsHienTai = null;
      return;
    }

    if (muc.tep) {
      cacTrang.push(muc);
      var li = document.createElement('li');
      li.className = 'ben__muc';
      var a = document.createElement('a');
      a.href = muc.tep;
      a.textContent = muc.ten;
      if (muc.tep.toLowerCase() === tepHienTai) {
        a.className = 'dang-xem';
        a.setAttribute('aria-current', 'page');
      }
      li.appendChild(a);
      damBaoDanhSach().appendChild(li);
    }
  });

  // Liệt kê mục trong trang từ h2[id] và [data-muc][id]
  var cacMuc = main.querySelectorAll('h2[id], [data-muc][id]');
  if (cacMuc.length > 0) {
    var khungTrong = document.createElement('div');
    khungTrong.className = 'ben__trong-trang';

    var tdTrong = document.createElement('div');
    tdTrong.className = 'ben__trong-trang-tieu-de';
    tdTrong.textContent = 'Trong trang này';
    khungTrong.appendChild(tdTrong);

    var ulCon = document.createElement('ul');
    ulCon.className = 'ben__muc-con';

    cacMuc.forEach(function (el) {
      var liCon = document.createElement('li');
      var aCon = document.createElement('a');
      aCon.href = '#' + el.id;
      var nhan = el.getAttribute('data-muc');
      aCon.textContent = nhan ? nhan + ' · ' + el.id.toUpperCase() : el.textContent.trim();
      if (nhan) aCon.textContent = nhan;
      liCon.appendChild(aCon);
      ulCon.appendChild(liCon);
    });

    khungTrong.appendChild(ulCon);
    aside.appendChild(khungTrong);
  }

  // Điều hướng Trước / Sau ở cuối trang
  var viTri = -1;
  for (var i = 0; i < cacTrang.length; i++) {
    if (cacTrang[i].tep.toLowerCase() === tepHienTai) {
      viTri = i;
      break;
    }
  }
  if (viTri !== -1) {
    var trong = main.querySelector('.trong');
    if (trong) {
      var chan = document.createElement('nav');
      chan.className = 'chan-trang-nav';
      chan.setAttribute('aria-label', 'Điều hướng trang');

      var truoc = document.createElement('span');
      if (viTri > 0) {
        var aTruoc = document.createElement('a');
        aTruoc.href = cacTrang[viTri - 1].tep;
        aTruoc.textContent = '← ' + cacTrang[viTri - 1].ten;
        truoc.appendChild(aTruoc);
      }
      chan.appendChild(truoc);

      var sau = document.createElement('span');
      if (viTri < cacTrang.length - 1) {
        var aSau = document.createElement('a');
        aSau.href = cacTrang[viTri + 1].tep;
        aSau.textContent = cacTrang[viTri + 1].ten + ' →';
        sau.appendChild(aSau);
      }
      chan.appendChild(sau);

      trong.appendChild(chan);
    }
  }

  // Nút bật/tắt sidebar trên màn hẹp
  var nutMenu = document.createElement('button');
  nutMenu.type = 'button';
  nutMenu.className = 'ben__nut-menu';
  nutMenu.textContent = '☰ Mục lục';
  nutMenu.setAttribute('aria-expanded', 'false');
  nutMenu.addEventListener('click', function () {
    var dangMo = aside.classList.toggle('mo');
    nutMenu.setAttribute('aria-expanded', dangMo ? 'true' : 'false');
    nutMenu.textContent = dangMo ? '✕ Đóng mục lục' : '☰ Mục lục';
  });
  aside.addEventListener('click', function (e) {
    if (e.target && e.target.tagName === 'A' && aside.classList.contains('mo')) {
      aside.classList.remove('mo');
      nutMenu.setAttribute('aria-expanded', 'false');
      nutMenu.textContent = '☰ Mục lục';
    }
  });
  document.body.appendChild(nutMenu);
})();
