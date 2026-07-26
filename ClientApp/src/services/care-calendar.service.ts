import { Injectable } from '@angular/core';
import { jsPDF } from 'jspdf';
import autoTable from 'jspdf-autotable';
import { PlantModel } from '../models/plant.interface';
import { ClimateRegion } from '../app/shared/components/region-picker-dialog/region-picker-dialog';

type Season = 'Winter' | 'Spring' | 'Summer' | 'Autumn';

interface MonthlyCare {
  month: string;
  season: Season;
  watering: string;
  fertilizing: string;
  tasks: string;
}

@Injectable({ providedIn: 'root' })
export class CareCalendarService {
  private readonly months = [
    'January', 'February', 'March', 'April', 'May', 'June',
    'July', 'August', 'September', 'October', 'November', 'December',
  ];

  // ---- PALETA (pink + sage, girly) ----
  private readonly pink: [number, number, number] = [233, 106, 148];      // pink dulce
  private readonly pinkLight: [number, number, number] = [252, 226, 236]; // pink foarte deschis
  private readonly pinkSoft: [number, number, number] = [248, 210, 224];  // pink mediu
  private readonly sage: [number, number, number] = [143, 163, 128];      // sage
  private readonly sageLight: [number, number, number] = [228, 234, 219]; // sage deschis
  private readonly cream: [number, number, number] = [253, 248, 245];     // crem fundal
  private readonly ink: [number, number, number] = [90, 74, 80];          // mov-gri text
  private readonly muted: [number, number, number] = [168, 150, 158];     // text sters

  private season(monthIndex: number): Season {
    if ([11, 0, 1].includes(monthIndex)) return 'Winter';
    if ([2, 3, 4].includes(monthIndex)) return 'Spring';
    if ([5, 6, 7].includes(monthIndex)) return 'Summer';
    return 'Autumn';
  }

  generatePdf(plant: PlantModel, region: ClimateRegion): void {
    const doc = new jsPDF();
    const pageW = doc.internal.pageSize.getWidth();
    const pageH = doc.internal.pageSize.getHeight();
    const plantType = String(plant.plantType ?? 'plant');
    const location = String(plant.location ?? 'Outdoor');

    // ---------- FUNDAL CREM ----------
    doc.setFillColor(...this.cream);
    doc.rect(0, 0, pageW, pageH, 'F');

    // bordură pastelată în jurul paginii
    doc.setDrawColor(...this.pinkSoft);
    doc.setLineWidth(1.2);
    doc.roundedRect(6, 6, pageW - 12, pageH - 12, 4, 4, 'S');

    // ---------- HEADER ----------
    doc.setFillColor(...this.pinkLight);
    doc.roundedRect(10, 12, pageW - 20, 38, 4, 4, 'F');

    // ghirlandă de floricele în header
    this.drawFlower(doc, 22, 29, this.pink, this.sage, 1);
    this.drawFlower(doc, pageW - 22, 22, this.sage, this.pink, 0.8);
    this.drawFlower(doc, pageW - 34, 34, this.pink, this.sage, 0.6);

    //titlu
    doc.setTextColor(196,62,106);
    doc.setFont('helvetica', 'bold');
    doc.setFontSize(21);
    doc.text('Seasonal Care Calendar', pageW / 2, 26, { align: 'center' });

    //subtitlu
    doc.setFont('helvetica', 'italic');
    doc.setFontSize(12);
    doc.setTextColor(95,118,80);
    doc.text(`~ a little love plan for ${plant.name} ~`, pageW / 2, 33, { align: 'center' });

    //categorie
    doc.setFont('helvetica', 'normal');
    doc.setFontSize(11);
    doc.setTextColor(0,0,0);
    doc.text(
      `${plantType}   •   ${location}   •   ${region} climate`,
      pageW / 2, 41, { align: 'center' }
    );

    // ---------- TABEL LUNAR ----------
    const rows: MonthlyCare[] = this.months.map((m, i) => {
      const s = this.season(i);
      return {
        month: m,
        season: s,
        watering: this.watering(plantType, location, region, s),
        fertilizing: this.fertilizing(plantType, s),
        tasks: this.tasks(plantType, s),
      };
    });

    const seasonFill: Record<Season, [number, number, number]> = {
      Spring: this.sageLight,
      Summer: this.pinkLight,
      Autumn: this.sageLight,
      Winter: this.pinkLight,
    };

    autoTable(doc, {
      startY: 56,
      margin: { left: 12, right: 12 },
      head: [['Month', 'Watering', 'Fertilizing', 'Tasks']],
      body: rows.map(r => [r.month, r.watering, r.fertilizing, r.tasks]),
      styles: {
        fontSize: 8,
        cellPadding: 2.5,
        textColor: this.ink,
        lineColor: this.pinkSoft,
        lineWidth: 0.1,
        valign: 'middle',
      },
      headStyles: {
        fillColor: this.pink,
        textColor: [255, 255, 255],
        fontStyle: 'bold',
        fontSize: 9,
        halign: 'center',
      },
      columnStyles: {
        0: { cellWidth: 22, fontStyle: 'bold', textColor: [0, 0, 0], halign: 'center' },
        1: { cellWidth: 39 },
        2: { cellWidth: 39 },
        3: { cellWidth: 'auto' },
      },
      didParseCell: (data) => {
        if (data.section === 'body') {
          const rowSeason = rows[data.row.index].season;
          data.cell.styles.fillColor = seasonFill[rowSeason];
        }
      },
    });

    // ---------- SFATURI PE SEZON ----------
    let y = (doc as any).lastAutoTable.finalY + 12;

    // titlu cu floricică
    this.drawFlower(doc, 16, y - 1, this.pink, this.sage, 0.6);
    doc.setFont('helvetica', 'bold');
    doc.setFontSize(14);
    doc.setTextColor(...this.pink);
    doc.text('Seasonal tips', 22, y);
    y += 8;

    const seasons: Season[] = ['Spring', 'Summer', 'Autumn', 'Winter'];
    const seasonColor: Record<Season, [number, number, number]> = {
      Spring: this.sage,
      Summer: this.pink,
      Autumn: this.sage,
      Winter: this.pink,
    };

    for (const s of seasons) {
      const tip = this.seasonalTip(plantType, location, region, s);
      if (y > 262) { doc.addPage(); y = 20; doc.setFillColor(...this.cream); doc.rect(0, 0, pageW, pageH, 'F'); }

      // pastilă rotunjită cu numele sezonului
      doc.setFillColor(...seasonColor[s]);
      doc.roundedRect(14, y - 4.5, 28, 8, 4, 4, 'F');
      doc.setTextColor(255, 255, 255);
      doc.setFont('helvetica', 'bold');
      doc.setFontSize(8);
      doc.text(s, 28, y, { align: 'center' });

      // textul sfatului
      doc.setTextColor(...this.ink);
      doc.setFont('helvetica', 'normal');
      doc.setFontSize(9);
      const lines = doc.splitTextToSize(tip, 148);
      doc.text(lines, 46, y);
      y += Math.max(lines.length * 4.5, 8) + 5;
    }

    // ---------- FOOTER ----------
    doc.setFillColor(...this.pinkLight);
    doc.roundedRect(10, pageH - 20, pageW - 20, 12, 3, 3, 'F');
    this.drawFlower(doc, 18, pageH - 14, this.sage, this.pink, 0.5);
    doc.setFont('helvetica', 'italic');
    doc.setFontSize(8);
    doc.setTextColor(...this.muted);
    doc.text(
      `Made with love by GardenMate  •  ${new Date().toLocaleDateString()}`,
      pageW / 2, pageH - 13, { align: 'center' }
    );

    doc.save(`${plant.name}-care-calendar.pdf`);
  }

  // floricică: petale + centru, cu scală ajustabilă
  private drawFlower(
    doc: jsPDF, cx: number, cy: number,
    petalColor: [number, number, number], centerColor: [number, number, number],
    scale = 1
  ): void {
    doc.setFillColor(...petalColor);
    const r = 2.4 * scale;
    const d = 3.2 * scale;
    const offsets = [
      [0, -d], [d * 0.95, -d * 0.3], [d * 0.6, d * 0.85],
      [-d * 0.6, d * 0.85], [-d * 0.95, -d * 0.3],
    ];
    for (const [dx, dy] of offsets) {
      doc.circle(cx + dx, cy + dy, r, 'F');
    }
    doc.setFillColor(...centerColor);
    doc.circle(cx, cy, 1.9 * scale, 'F');
  }

  // ================= REGULI DE ÎNGRIJIRE PE CATEGORIE =================

  private watering(type: string, location: string, region: string, season: Season): string {
    const dry = region === 'Arid' || region === 'Mediterranean';
    const indoor = location === 'Indoor';

    switch (type) {
      case 'Succulent':
      case 'Cactus':
        if (season === 'Winter') return 'Every 3-4 weeks, keep dry';
        if (season === 'Summer') return dry ? 'Every 10-14 days' : 'Every 2 weeks';
        return 'Every 2-3 weeks';

      case 'Fern':
        if (season === 'Summer') return 'Keep constantly moist, mist often';
        if (season === 'Winter') return 'Weekly, never let dry out';
        return '2-3× per week, high humidity';

      case 'Herb':
        if (season === 'Summer') return dry ? '2-3× per week' : '2× per week';
        if (season === 'Winter') return indoor ? 'Weekly, sparingly' : 'Every 10 days';
        return '2× per week';

      case 'Vegetable':
        if (season === 'Summer') return 'Daily in heat, deep watering';
        if (season === 'Spring') return '3-4× per week';
        if (season === 'Autumn') return '2× per week, tapering';
        return 'Minimal (off-season)';

      case 'Tree':
      case 'Shrub':
        if (season === 'Summer') return dry ? 'Deep soak 2× per week' : 'Weekly deep watering';
        if (season === 'Winter') return 'Only if soil dry & unfrozen';
        return 'Weekly, deep at the roots';

      case 'Vine':
        if (season === 'Summer') return '2-3× per week, consistent';
        if (season === 'Winter') return 'Every 2 weeks, reduce';
        return 'Weekly';

      case 'Flower':
      default:
        if (season === 'Summer') return dry ? '3-4× per week' : '2× per week';
        if (season === 'Winter') return 'Every 10-14 days, reduce';
        return 'Weekly, check topsoil';
    }
  }

  private fertilizing(type: string, season: Season): string {
    switch (type) {
      case 'Succulent':
      case 'Cactus':
        return season === 'Summer' ? 'Once, diluted cactus feed' : 'None';

      case 'Fern':
        if (season === 'Spring' || season === 'Summer') return 'Monthly, half-strength';
        return 'None (rest)';

      case 'Herb':
        if (season === 'Spring' || season === 'Summer') return 'Every 3-4 weeks, light feed';
        return 'None';

      case 'Vegetable':
        if (season === 'Spring') return 'At planting + every 2 weeks';
        if (season === 'Summer') return 'Every 2 weeks, high potassium';
        if (season === 'Autumn') return 'Stop 3-4 weeks before frost';
        return 'None';

      case 'Tree':
      case 'Shrub':
        if (season === 'Spring') return 'Slow-release, once';
        if (season === 'Autumn') return 'Optional root feed';
        return 'None';

      case 'Vine':
        if (season === 'Spring') return 'Balanced feed monthly';
        if (season === 'Summer') return 'Monthly during growth';
        return 'None';

      case 'Flower':
      default:
        if (season === 'Spring') return 'Start monthly feeding';
        if (season === 'Summer') return 'Monthly, bloom booster';
        if (season === 'Autumn') return 'Last feed early, then stop';
        return 'None (dormant)';
    }
  }

  private tasks(type: string, season: Season): string {
    const base: Record<Season, string> = {
      Spring: 'Repot if rootbound, check new growth, prune dead parts',
      Summer: 'Watch for pests, shade on hot days, deadhead spent blooms',
      Autumn: 'Reduce watering, clear debris, prepare for dormancy',
      Winter: 'Shield from cold drafts, minimal handling, inspect for rot',
    };

    switch (type) {
      case 'Succulent':
      case 'Cactus':
        if (season === 'Winter') return 'Cool dry rest, no repotting, watch for etiolation';
        if (season === 'Spring') return 'Repot in gritty mix, resume light watering';
        return base[season];

      case 'Fern':
        if (season === 'Summer') return 'Mist daily, keep out of direct sun, divide if crowded';
        if (season === 'Winter') return 'Keep humid, trim brown fronds';
        return base[season];

      case 'Herb':
        if (season === 'Summer') return 'Pinch tips to bush out, harvest before flowering';
        if (season === 'Spring') return 'Sow/transplant, thin seedlings';
        return base[season];

      case 'Vegetable':
        if (season === 'Spring') return 'Sow seeds, harden off seedlings, add supports';
        if (season === 'Summer') return 'Harvest often, mulch, watch for blight & pests';
        if (season === 'Autumn') return 'Final harvest, clear beds, sow cover crops';
        return 'Plan next season, clean tools';

      case 'Tree':
      case 'Shrub':
        if (season === 'Winter') return 'Dormant prune, mulch base, protect young bark';
        if (season === 'Spring') return 'Prune for shape, feed, check for new buds';
        return base[season];

      case 'Vine':
        if (season === 'Spring') return 'Train onto support, tie new shoots';
        if (season === 'Summer') return 'Prune runners, watch weight on trellis';
        return base[season];

      case 'Flower':
      default:
        return base[season];
    }
  }

  private seasonalTip(type: string, location: string, region: string, season: Season): string {
    const indoor = location === 'Indoor';
    const dry = region === 'Arid' || region === 'Mediterranean';
    const cold = region === 'Continental' || region === 'Temperate';

    const generic: Record<Season, string> = {
      Spring: `Growth resumes — ${indoor ? 'move closer to a bright window and rotate weekly' : 'gradually acclimate outdoor plants after the last frost'}. Ideal time to repot and divide.`,
      Summer: `Peak growing season. ${dry ? 'Mulch to hold soil moisture and water in the early morning.' : 'Watch humidity and keep good airflow to prevent fungal issues.'}`,
      Autumn: `Growth slows. Ease off feeding and watering. ${indoor ? 'Reduce care as daylight shortens.' : 'Protect tender plants before the first frost.'}`,
      Winter: `Dormancy for most plants. ${cold ? 'Guard from freezing; bring vulnerable pots indoors.' : 'Keep watering minimal and skip fertilizing.'}`,
    };

    if (type === 'Succulent' || type === 'Cactus') {
      if (season === 'Winter') return 'Give a cool, dry rest with lots of light. Overwatering now is the top cause of rot.';
      if (season === 'Summer') return `Loves the heat, but ${dry ? 'even arid-climate plants enjoy a deep drink every couple of weeks.' : 'ensure sharp drainage so roots never sit wet.'}`;
    }
    if (type === 'Vegetable' && season === 'Summer') {
      return 'Consistent watering prevents cracking and blossom-end rot. Harvest frequently to keep plants productive.';
    }
    if (type === 'Fern') {
      return `Ferns crave humidity. ${indoor ? 'Group with other plants or use a pebble tray.' : 'Keep in dappled shade and never let the crown dry out.'}`;
    }

    return generic[season];
  }
}